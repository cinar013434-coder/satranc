const CACHE = "voidchess-v1";
const ASSETS = ["/satranc/", "/satranc/index.html", "/satranc/manifest.webmanifest"];

self.addEventListener("install", (e) => {
  e.waitUntil(caches.open(CACHE).then((c) => c.addAll(ASSETS)));
});

self.addEventListener("fetch", (e) => {
  e.respondWith(
    caches.match(e.request).then((res) => res || fetch(e.request))
    
  );
});
