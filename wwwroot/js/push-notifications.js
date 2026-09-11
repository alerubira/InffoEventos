// Registrar Service Worker

let serviceWorkerRegistration = null;

if ('serviceWorker' in navigator) {

    navigator.serviceWorker.register('/service-worker.js')
        .then(registration => {

            serviceWorkerRegistration = registration;

            // Comprobar inmediatamente si existe una versión nueva
            registration.update();

            console.log(
                'Service Worker registrado:',
                registration.scope
            );
        })
        .catch(error => {

            console.error(
                'Error al registrar el Service Worker:',
                error
            );
        });
}