// Registrar Service Worker
navigator.serviceWorker.ready.then(r => console.log(r))
let serviceWorkerRegistration = null;

if ('serviceWorker' in navigator) {

    navigator.serviceWorker.register('/service-worker.js')
        .then(registration => {

            serviceWorkerRegistration = registration;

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


// Controlar el envío del formulario
const formSuscripcion = document.getElementById('formSuscripcion');

if (formSuscripcion) {

    formSuscripcion.addEventListener('submit', async function (event) {

    const permiso = Notification.permission;

    console.log('Estado actual del permiso:', permiso);

    // El navegador no soporta notificaciones
    if (!('Notification' in window)) {

        event.preventDefault();

        mostrarMensaje(
            'Tu navegador no permite recibir notificaciones. No es posible completar la inscripción.'
        );

        return;
    }

    // El permiso ya está concedido
        if (permiso === 'granted') {

            console.log('Permiso ya concedido. Continuando...');

            event.preventDefault();

            const suscripcionCreada = await suscribirPush();

            if (suscripcionCreada) {
                formSuscripcion.submit();
            }

            return;
        }

    // El usuario todavía no decidió
    if (permiso === 'default') {

        event.preventDefault();

        const nuevoPermiso =
            await Notification.requestPermission();

        console.log(
            'Resultado de la solicitud:',
            nuevoPermiso
        );

        if (nuevoPermiso === 'granted') 
        {

            const suscripcionCreada = await suscribirPush();
                if (suscripcionCreada) 
                {
                    formSuscripcion.submit();
                }

        } else {

            mostrarMensaje(
                'Necesitamos que permitas las notificaciones para poder completar la inscripción.'
            );
        }

        return;
    }

    // El usuario bloqueó las notificaciones
    if (permiso === 'denied') {

        event.preventDefault();

        mostrarMensaje(
            'Las notificaciones están bloqueadas para este sitio. ' +
            'Habilitalas desde los permisos del navegador y luego intentá nuevamente.'
        );

        return;
    }

});
}


// Mostrar mensaje de error relacionado con las notificaciones
function mostrarMensaje(mensaje) {

    const elemento =
        document.getElementById('mensajeNotificaciones');

    if (!elemento)
        return;

    elemento.textContent = mensaje;
    elemento.classList.remove('d-none');
}
async function suscribirPush() {

    if (!serviceWorkerRegistration) {

        mostrarMensaje(
            'No se pudo preparar el sistema de notificaciones. Intentá nuevamente.'
        );

        return false;
    }

    try {

        const publicKey = document
            .querySelector('meta[name="vapid-public-key"]')
            .getAttribute('content');

        const suscripcion =
            await serviceWorkerRegistration.pushManager.subscribe({
                userVisibleOnly: true,
                applicationServerKey:
                    urlBase64ToUint8Array(publicKey)
            });

        console.log(
            'Suscripción Push creada:',
            suscripcion
        );

        const endpoint = suscripcion.endpoint;

        const p256dh = btoa(
            String.fromCharCode(
                ...new Uint8Array(
                    suscripcion.getKey('p256dh')
                )
            )
        );

        const auth = btoa(
            String.fromCharCode(
                ...new Uint8Array(
                    suscripcion.getKey('auth')
                )
            )
        );

        document.querySelector('[name="Endpoint"]').value =
            endpoint;

        document.querySelector('[name="P256dh"]').value =
            p256dh;

        document.querySelector('[name="Auth"]').value =
            auth;

        console.log('Endpoint:', endpoint);
        console.log('p256dh:', p256dh);
        console.log('auth:', auth);

        return true;
    }
    catch (error) {

        console.error(
            'Error al crear la suscripción Push:',
            error
        );

        mostrarMensaje(
            'No se pudo activar la recepción de notificaciones. Intentá nuevamente.'
        );

        return false;
    }
}
function urlBase64ToUint8Array(base64String) {

    const padding = '='.repeat(
        (4 - base64String.length % 4) % 4
    );

    const base64 = (
        base64String + padding
    )
        .replace(/-/g, '+')
        .replace(/_/g, '/');

    const rawData = window.atob(base64);

    return Uint8Array.from(
        [...rawData].map(char => char.charCodeAt(0))
    );
}