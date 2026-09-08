self.addEventListener('push', event => {
    const data = event.data ? event.data.json() : {};

    event.waitUntil(
        self.registration.showNotification(
            data.title || 'InffoEventos',
            {
                body: data.body || 'Tenés una nueva novedad.',
                icon: '/images/icono.png'
            }
        )
    );
});