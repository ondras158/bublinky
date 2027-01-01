// Keeps the whole game in the browser's cache so it also starts without internet.
// The cache name changes with every build, so a new version replaces the old one.
const CACHE = "bublinkytest-1.0-5522588c1e9561e9c78749a5e5d2d9b3.data.unityweb";
// Pictures, music and voices: loaded after the menu, and kept as long as they do not change, so a new version is a small download.
const PACK_CACHE = "bublinkytest-packs";
const PACKS = ["Build/pack_tune_33df32989ef5.bin", "Build/pack_animals_04a275305942.bin", "Build/pack_things_6ef61ffac6fa.bin", "Build/pack_at_garden_3c8427275f54.bin", "Build/pack_at_room_0fa1d248a23f.bin", "Build/pack_at_forest_98460653a1b3.bin", "Build/pack_at_beach_e83f054f28bd.bin", "Build/pack_at_doctor_5734f49a1123.bin", "Build/pack_at_bath_977d2841a29f.bin", "Build/pack_at_picnic_f65e9d3da487.bin", "Build/pack_nature_b437c2b2d078.bin", "Build/pack_wild_b65874b38f6a.bin", "Build/pack_at_winter_9a9ba7aac456.bin", "Build/pack_say_a_228c1b14667f.bin", "Build/pack_at_town_d6120433687b.bin", "Build/pack_at_zoo_fe8d90121c34.bin", "Build/pack_at_water_ed18f5d4e095.bin", "Build/pack_at_site_1dbc2e1576a9.bin", "Build/pack_at_space_9ca5ec7cc520.bin", "Build/pack_at_rain_be94b6ee5b66.bin", "Build/pack_at_candy_31353e153b83.bin", "Build/pack_at_garage_cf37efc3d49a.bin", "Build/pack_at_shop_daf79a9256c7.bin", "Build/pack_at_table_d083e5fd2d89.bin", "Build/pack_sounds_1b75f813e90d.bin", "Build/pack_build_98dfdbfce9eb.bin", "Build/pack_wheels_651f213ff1d7.bin", "Build/pack_cook_0612c2679fe9.bin", "Build/pack_say_b_bd88f8bf9689.bin", "Build/pack_say_c_c8dd8f680c1a.bin", "Build/pack_say_d_a496f36822be.bin", "Build/pack_music_d0a206cd2bb7.bin", "Build/pack_song_b1caf0804a77.bin", "Build/pack_voice_2826eede47e6.bin"];
const FILES = [
  "./",
  "index.html",
  "manifest.webmanifest",
  "TemplateData/icons/icon.svg",
  "TemplateData/logo.png",
  "TemplateData/icons/icon-180.png",
  "TemplateData/icons/icon-192.png",
  "TemplateData/icons/icon-512.png",
  "Build/ceebeaa433ac4f3acf091e3f5be7a9c1.loader.js",
  "Build/45e3399ac23f9e99785441c1dfe75f38.framework.js.unityweb",
  "Build/5522588c1e9561e9c78749a5e5d2d9b3.data.unityweb",
  "Build/2d10c37ea4c6ba5fec914f264f077dac.wasm.unityweb",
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
