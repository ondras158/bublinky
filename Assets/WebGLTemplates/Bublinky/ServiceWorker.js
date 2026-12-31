// Keeps the whole game in the browser's cache so it also starts without internet.
// The cache name changes with every build, so a new version replaces the old one.
const CACHE = "bublinky-{{{ PRODUCT_VERSION }}}-{{{ DATA_FILENAME }}}";
// Pictures, music and voices: loaded after the menu, and kept as long as they do not change, so a new version is a small download.
const PACK_CACHE = "bublinky-packs";
const PACKS = [/*PACKS*/];
const FILES = [
  "./",
  "index.html",
  "manifest.webmanifest",
  "TemplateData/icons/icon.svg",
  "TemplateData/logo.png",
  "TemplateData/icons/icon-180.png",
  "TemplateData/icons/icon-192.png",
  "TemplateData/icons/icon-512.png",
  "Build/{{{ LOADER_FILENAME }}}",
  "Build/{{{ FRAMEWORK_FILENAME }}}",
  "Build/{{{ DATA_FILENAME }}}",
#if USE_WASM
  "Build/{{{ CODE_FILENAME }}}",
#endif
];

self.addEventListener("install", e => {
  e.waitUntil(caches.open(CACHE).then(c => c.addAll(FILES)).then(() => self.skipWaiting()));
});

self.addEventListener("activate", e => {
  e.waitUntil(caches.keys()
    .then(keys => Promise.all(keys.filter(k => k.startsWith("bublinky-") && k !== CACHE && k !== PACK_CACHE).map(k => caches.delete(k))))
    .then(() => caches.open(PACK_CACHE)).then(c => c.keys().then(old => Promise.all(old.filter(r => !PACKS.some(p => r.url.endsWith("/" + p))).map(r => c.delete(r)))))
    .then(() => self.clients.claim()));
});

// one pack, from the cache or from the network; who asks while it is being downloaded waits for it and gets the stored copy
const busy = {};
async function pack(url) {
  while (busy[url]) await busy[url];
  let done;
  busy[url] = new Promise(r => { done = () => { delete busy[url]; r(); }; });
  try {
    const c = await caches.open(PACK_CACHE), hit = await c.match(url);
    if (hit) { done(); return hit; }
    const res = await fetch(url);
    if (res.ok) c.put(url, res.clone()).catch(() => {}).then(done); else done();
    return res;
  } catch (x) { done(); throw x; }
}
// the page is running: fetch what is still missing, so the game can be played without internet
self.addEventListener("message", e => {
  if (e.data !== "packs") return;
  e.waitUntil((async () => {
    for (const p of PACKS) {
      try { const url = new URL(p, self.registration.scope).href; const r = await pack(url); if (r.body) await r.body.cancel(); if (busy[url]) await busy[url]; } catch (x) { return; }
    }
  })());
});

self.addEventListener("fetch", e => {
  if (e.request.method !== "GET") return;
  const url = new URL(e.request.url);
  if (url.origin !== location.origin) return;
  if (PACKS.some(p => url.pathname.endsWith("/" + p))) { e.respondWith(pack(url.href)); return; }
  // the page itself: try the network first (to pick up a new version), fall back to the cached copy offline
  if (e.request.mode === "navigate") {
    e.respondWith(fetch(e.request).catch(() => caches.match("index.html")));
    return;
  }
  // everything else: cached copy first, network otherwise
  e.respondWith(caches.match(e.request).then(hit => hit || fetch(e.request).then(res => {
    if (res.ok) { const copy = res.clone(); caches.open(CACHE).then(c => c.put(e.request, copy)); }
    return res;
  })));
});
