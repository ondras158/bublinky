// Keeps the whole game in the browser's cache so it also starts without internet.
// The cache name changes with every build, so a new version replaces the old one.
const CACHE = "bublinkytest-1.0-3af9fee9fda719c17feaba93ed429f98.data.unityweb";
// Pictures, music and voices: loaded after the menu, and kept as long as they do not change, so a new version is a small download.
const PACK_CACHE = "bublinkytest-packs";
const PACKS = ["Build/pack_tune_33df32989ef5.bin", "Build/pack_animals_4e3c558fbad1.bin", "Build/pack_places_2a324a333993.bin", "Build/pack_things_b233da6a8faa.bin", "Build/pack_nature_76bffefbc66a.bin", "Build/pack_sounds_1b75f813e90d.bin", "Build/pack_build_98dfdbfce9eb.bin", "Build/pack_wheels_651f213ff1d7.bin", "Build/pack_cook_0612c2679fe9.bin", "Build/pack_music_d0a206cd2bb7.bin", "Build/pack_song_b1caf0804a77.bin", "Build/pack_voice_2826eede47e6.bin"];
const FILES = [
  "./",
  "index.html",
  "manifest.webmanifest",
  "TemplateData/icons/icon.svg",
  "TemplateData/logo.png",
  "TemplateData/icons/icon-180.png",
  "TemplateData/icons/icon-192.png",
  "TemplateData/icons/icon-512.png",
  "Build/7f8055525d9ac5cb65d1d7613fc794ad.loader.js",
  "Build/45e3399ac23f9e99785441c1dfe75f38.framework.js.unityweb",
  "Build/3af9fee9fda719c17feaba93ed429f98.data.unityweb",
  "Build/ba2999e4752e88ac8d8c95db37fa1e1d.wasm.unityweb",
];

self.addEventListener("install", e => {
  e.waitUntil(caches.open(CACHE).then(c => c.addAll(FILES)).then(() => self.skipWaiting()));
});

self.addEventListener("activate", e => {
  e.waitUntil(caches.keys()
    .then(keys => Promise.all(keys.filter(k => k.startsWith("bublinkytest-") && k !== CACHE && k !== PACK_CACHE).map(k => caches.delete(k))))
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
