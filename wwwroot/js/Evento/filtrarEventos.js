document.addEventListener("DOMContentLoaded", () => {

    const tablaEventos = document.getElementById("tablaEventos");

    async function filtrarEventos(parametro, valor, mensajeError) {

        const url = valor === ""
            ? "/Evento/Filtrar"
            : `/Evento/Filtrar?${parametro}=${valor}`;

        try {
            const respuesta = await fetch(url);
            if (!respuesta.ok ) {
                throw new Error(mensajeError);
            }
            const html = await respuesta.text();

            tablaEventos.innerHTML = html;
            return html.includes("card-evento");
        }
        catch (error) {
            tablaEventos.innerHTML = `
                <div class="alert alert-danger mt-3">
                     ${mensajeError}
                </div>
            `;
            return false;
        }
    }


    // Filtro: estado de evento
    const filtroEstadoEvento =
        document.getElementById("filtroEstadoEvento");

    filtroEstadoEvento.addEventListener("change", () => {
        if (filtroEstadoEvento.value !== "0") 
        {
            filtrarEventos(
                "estadoEvento",
                filtroEstadoEvento.value,
                "No se pudieron cargar los eventos por estado."
            );
        }
    });
    // Filtro: vencidos eliminables
    const filtroVencidosEliminables =
        document.getElementById("filtroVencidosEliminables");

    filtroVencidosEliminables.addEventListener("change", () => {
        if (filtroVencidosEliminables.value !== "0") 
        {
            filtrarEventos(
                "vencidosEliminables",
                filtroVencidosEliminables.value,
                "No se pudieron cargar los eventos vencidos eliminables."
            );
        }
    });
})