self.addEventListener('install', event => {

    self.skipWaiting();

});


self.addEventListener('activate', event => {

    event.waitUntil(
        clients.claim()
    );

});


self.addEventListener('push', event => {

    const data = event.data
        ? event.data.json()
        : {};

    event.waitUntil(
        self.registration.showNotification(
            data.Titulo,
            {
                body: data.Mensaje,
                image: data.Imagen || '/images/icono.png',
                data: {
                    url: data.Url || '/'
                }
            }
        )
    );

});
self.addEventListener('notificationclick', event => {

    event.notification.close();

    const url = event.notification.data?.url;

    if (!url)
        return;

    event.waitUntil(
        clients.openWindow(url)
    );

});