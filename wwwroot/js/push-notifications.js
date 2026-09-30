// Registrar Service Worker

let serviceWorkerRegistration = null;

if ('serviceWorker' in navigator) {

    navigator.serviceWorker.register('/service-worker.js')
        .then(async registration => {

            serviceWorkerRegistration = registration;

            // Comprobar si existe una versión nueva
            registration.update();

            // Recuperar una suscripción existente
            const suscripcion =
                await registration.pushManager.getSubscription();

            if (suscripcion) {

                cargarDatosSuscripcion(suscripcion);
            }
        })
        .catch(error => {

             mostrarToast(
            'Error Interno: No se pudo registrar el Servicio de Notificaciones. Intentá nuevamente.',
            false
        );
        });
}


// Controlar el envío del formulario

const formSuscripcion =
    document.getElementById('formSuscripcion');

if (formSuscripcion) {

    formSuscripcion.addEventListener('submit', async function (event) {

        event.preventDefault();

        // Comprobar soporte del navegador
        if (!('Notification' in window) ||
            !('serviceWorker' in navigator) ||
            !('PushManager' in window)) {

            mostrarToast(
                'Tu navegador no permite recibir notificaciones. No es posible completar la inscripción.',
                false
            );

            return;
        }

        const permiso = Notification.permission;

        // El usuario bloqueó las notificaciones
        if (permiso === 'denied') {

            mostrarToast(
                'Las notificaciones están bloqueadas para este sitio. Habilitalas desde los permisos del navegador y luego intentá nuevamente.',
                false
            );

            return;
        }

        // Solicitar autorización si todavía no decidió
        if (permiso === 'default') {

            const nuevoPermiso =
                await Notification.requestPermission();

            

            if (nuevoPermiso !== 'granted') {

                mostrarToast(
                    'Necesitamos que permitas las notificaciones para poder completar la inscripción.',
                    false
                );

                return;
            }
        }

        // Asegurar que el Service Worker esté listo
        try {

            const registration =
                await navigator.serviceWorker.ready;

            serviceWorkerRegistration = registration;

            // Reutilizar la suscripción si ya existe
            let suscripcion =
                await registration.pushManager.getSubscription();

            // Crear una suscripción solamente si no existe
            if (!suscripcion) {

                const suscripcionCreada =
                    await suscribirPush();

                if (!suscripcionCreada) {
                    return;
                }

                suscripcion =
                    await registration.pushManager.getSubscription();
            }

            if (!suscripcion) {

                mostrarToast(
                    'No se pudo obtener la suscripción a las notificaciones. Intentá nuevamente.',
                    false
                );

                return;
            }

            // Cargar siempre los datos de la suscripción
            cargarDatosSuscripcion(suscripcion);

            // Enviar el formulario cuando los datos estén completos
            if (
                document.querySelector('[name="Endpoint"]').value &&
                document.querySelector('[name="P256dh"]').value &&
                document.querySelector('[name="Auth"]').value
            ) {

                formSuscripcion.submit();

            } else {

                mostrarToast(
                    'No se pudieron preparar los datos de la suscripción. Intentá nuevamente.',
                    false
                );
            }

        }
        catch (error) {


            mostrarToast(
                'No se pudo preparar el sistema de notificaciones. Intentá nuevamente.',
                false
            );
            
        }
    });
}


// Cargar los datos de una suscripción existente o nueva

function cargarDatosSuscripcion(suscripcion) {

    const datos = suscripcion.toJSON();

    document.querySelector('[name="Endpoint"]').value =
        datos.endpoint || '';

    document.querySelector('[name="P256dh"]').value =
        datos.keys?.p256dh || '';

    document.querySelector('[name="Auth"]').value =
        datos.keys?.auth || '';

   
}


// Mostrar mensaje de error relacionado con las notificaciones

function mostrarMensaje(mensaje) {

    const elemento =
        document.getElementById('mensajeNotificaciones');

    if (!elemento) {
        return;
    }

    elemento.textContent = mensaje;
    elemento.classList.remove('d-none');
}


// Crear una suscripción Push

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

        

        cargarDatosSuscripcion(suscripcion);

        return true;
    }
    catch (error) {

        mostrarMensaje(
            'No se pudo activar la recepción de notificaciones. Intentá nuevamente.'
        );

        return false;
    }
}


// Convertir la clave pública VAPID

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