document.addEventListener("DOMContentLoaded", () => {

    const tablaPagosAuspiciantes = document.getElementById("tablaPagosAuspiciantes");

    async function filtrarPagosAuspiciante(parametro, valor, mensajeError) {

        const url = valor === ""
            ? "/PagoAuspiciante/Filtrar"
            : `/PagoAuspiciante/Filtrar?${parametro}=${valor}`;

        try {
            const respuesta = await fetch(url);

            if (!respuesta.ok) {
                throw new Error(mensajeError);
            }

            const html = await respuesta.text();

            tablaPagosAuspiciantes.innerHTML = html;
        }
        catch (error) {
            console.error(error);

            tablaPagosAuspiciantes.innerHTML = `
                <div class="alert alert-danger mt-3">
                    ${mensajeError}
                </div>
            `;
        }
    }


    // Filtro: Requiere factura
    const filtroPagoAuspicianteFactura =
        document.getElementById("filtroPagoAuspicianteFactura");

    filtroPagoAuspicianteFactura.addEventListener("change", () => {

        filtrarPagosAuspiciante(
            "factura",
            filtroPagoAuspicianteFactura.value,
            "No se pudieron cargar los pagos de auspiciantes que requieren factura."
        );
    });


    // Filtro: Factura entregada
    const filtroPagoAuspicianteFacturaEntregada =
        document.getElementById("filtroPagoAuspicianteFacturaEntregada");

    filtroPagoAuspicianteFacturaEntregada.addEventListener("change", () => {

        filtrarPagosAuspiciante(
            "facturaEntregada",
            filtroPagoAuspicianteFacturaEntregada.value,
            "No se pudieron cargar los pagos de auspiciantes según el estado de la factura."
        );
    });


    // Filtro: Estado
    const filtroPagoAuspicianteEstado =
        document.getElementById("filtroPagoAuspicianteEstado");

    filtroPagoAuspicianteEstado.addEventListener("change", () => {

        filtrarPagosAuspiciante(
            "estado",
            filtroPagoAuspicianteEstado.value,
            "No se pudieron cargar los pagos de auspiciantes por su estado."
        );
    });

});