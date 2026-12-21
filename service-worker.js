/* Manifest version: crYLK6hX */
self.importScripts("./service-worker-assets.js");
self.addEventListener("install", event => event.waitUntil(install()));
self.addEventListener("activate", event => event.waitUntil(removeOldCaches()));
self.addEventListener("fetch", event => {
    if (event.request.method === "GET") {
        event.respondWith(serve(event.request));
    }
});

const scope = self.registration.scope;
const cachePrefix = "developer-tools:" + scope + ":";
const cacheName = cachePrefix + self.assetsManifest.version;
const offlineAssets = /\.(?:dll|pdb|wasm|html|js|json|css|woff2?|png|jpe?g|gif|ico|blat|dat)$/;

async function install() {
    const cacheKeys = await caches.keys();
    const recoveringLegacyWorker = self.registration.active &&
        !cacheKeys.some(key => key.startsWith(cachePrefix));

    const requests = self.assetsManifest.assets
        .filter(asset => offlineAssets.test(asset.url) && asset.url !== "service-worker.js")
        .map(asset => {
            const isShell = asset.url === "index.html";
            // Cloudflare redirects index.html to the directory URL. A redirected
            // response is invalid for a navigation handled by a service worker.
            const url = isShell ? scope : new URL(asset.url, scope);
            return new Request(url, {
                integrity: asset.hash,
                cache: "no-cache",
                redirect: isShell ? "error" : "follow"
            });
        });

    const cache = await caches.open(cacheName);
    try {
        await cache.addAll(requests);
    } catch (error) {
        await caches.delete(cacheName);
        throw error;
    }

    // Replace the legacy worker once, including in profiles where it blocks navigation.
    if (recoveringLegacyWorker) {
        await self.skipWaiting();
    }
}

async function removeOldCaches() {
    const keys = await caches.keys();
    await Promise.all(keys
        .filter(key => key.startsWith(cachePrefix) && key !== cacheName)
        .map(key => caches.delete(key)));
}

async function serve(request) {
    const cache = await caches.open(cacheName);
    const cached = await cache.match(request.mode === "navigate" ? scope : request);
    return cached || fetch(request);
}
