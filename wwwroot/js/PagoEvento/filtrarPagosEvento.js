document.addEventListener("DOMContentLoaded", () => {

    const filtroPagoEventoFactura = document.getElementById("filtroPagoEventoFactura");
    const tablaPagosEventos = document.getElementById("tablaPagosEventos");

    filtroPagoEventoFactura.addEventListener("change", async () => {

        const factura = filtroPagoEventoFactura.value;

        const url = factura === ""
            ? "/PagoEvento/Filtrar"
            : `/PagoEvento/Filtrar?factura=${factura}`;

        try {
            const respuesta = await fetch(url);

            if (!respuesta.ok) {
                throw new Error("No se pudo obtener los pagos de eventos que requierenfactura.");
            }

            const html = await respuesta.text();

            tablaPagosEventos.innerHTML = html;
        }
        catch (error) {
            console.error(error);

            tablaPagosEventos.innerHTML = `
                <div class="alert alert-danger mt-3">
                    No se pudieron cargar los pagos de eventos que requieren factura.
                </div>
            `;
        }
    });
    const filtroPagoEventoFacturaEntregada = document.getElementById("filtroPagoEventoFacturaEntregada");
    filtroPagoEventoFacturaEntregada.addEventListener("change", async () => {

        const facturaEntregada = filtroPagoEventoFacturaEntregada.value;

        const url = facturaEntregada === ""
            ? "/PagoEvento/Filtrar"
            : `/PagoEvento/Filtrar?facturaEntregada=${facturaEntregada}`;

        try {
            const respuesta = await fetch(url);

            if (!respuesta.ok) {
                throw new Error("No se pudo obtener los pagos de eventos que con facturacion Entregada.");
            }

            const html = await respuesta.text();

            tablaPagosEventos.innerHTML = html;
        }
        catch (error) {
            console.error(error);

            tablaPagosEventos.innerHTML = `
                <div class="alert alert-danger mt-3">
                    No se pudieron cargar los pagos de eventos con factura entregada.
                </div>
            `;
        }
    });
     const filtroPagoEventoEstado = document.getElementById("filtroPagoEventoEstado");
    filtroPagoEventoEstado.addEventListener("change", async () => {

        const estado = filtroPagoEventoEstado.value;

        const url = estado === ""
            ? "/PagoEvento/Filtrar"
            : `/PagoEvento/Filtrar?estado=${estado}`;

        try {
            const respuesta = await fetch(url);

            if (!respuesta.ok) {
                throw new Error("No se pudo obtener los pagos de eventos por su estado.");
            }

            const html = await respuesta.text();

            tablaPagosEventos.innerHTML = html;
        }
        catch (error) {
            console.error(error);

            tablaPagosEventos.innerHTML = `
                <div class="alert alert-danger mt-3">
                    No se pudieron cargar los pagos de eventos por su estado.
                </div>
            `;
        }
    });
});