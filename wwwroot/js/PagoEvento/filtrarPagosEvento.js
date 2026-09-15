document.addEventListener("DOMContentLoaded", () => {

    const tablaPagosEventos = document.getElementById("tablaPagosEventos");

    async function filtrarPagosEvento(parametro, valor, mensajeError) {

        const url = valor === ""
            ? "/PagoEvento/Filtrar"
            : `/PagoEvento/Filtrar?${parametro}=${valor}`;

        try {
            const respuesta = await fetch(url);

            if (!respuesta.ok) {
                throw new Error(mensajeError);
            }

            const html = await respuesta.text();

            tablaPagosEventos.innerHTML = html;
        }
        catch (error) {
            console.error(error);

            tablaPagosEventos.innerHTML = `
                <div class="alert alert-danger mt-3">
                    ${mensajeError}
                </div>
            `;
        }
    }


    // Filtro: Requiere factura
    const filtroPagoEventoFactura =
        document.getElementById("filtroPagoEventoFactura");

    filtroPagoEventoFactura.addEventListener("change", () => {

        filtrarPagosEvento(
            "factura",
            filtroPagoEventoFactura.value,
            "No se pudieron cargar los pagos de eventos que requieren factura."
        );
    });


    // Filtro: Factura entregada
    const filtroPagoEventoFacturaEntregada =
        document.getElementById("filtroPagoEventoFacturaEntregada");

    filtroPagoEventoFacturaEntregada.addEventListener("change", () => {

        filtrarPagosEvento(
            "facturaEntregada",
            filtroPagoEventoFacturaEntregada.value,
            "No se pudieron cargar los pagos de eventos según el estado de la factura."
        );
    });


    // Filtro: Estado
    const filtroPagoEventoEstado =
        document.getElementById("filtroPagoEventoEstado");

    filtroPagoEventoEstado.addEventListener("change", () => {

        filtrarPagosEvento(
            "estado",
            filtroPagoEventoEstado.value,
            "No se pudieron cargar los pagos de eventos por su estado."
        );
    });

});