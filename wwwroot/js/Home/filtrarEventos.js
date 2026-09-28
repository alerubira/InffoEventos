document.addEventListener("DOMContentLoaded", () => {

    const tablaEventos = document.getElementById("tablaEventos");

    async function filtrarEventos(parametro, valor, mensajeError) {

        const url = valor === ""
            ? "/Home/Filtrar"
            : `/Home/Filtrar?${parametro}=${valor}`;

        try {
            const respuesta = await fetch(url);

            if (!respuesta.ok) {
                throw new Error(mensajeError);
            }

            const html = await respuesta.text();

            tablaEventos.innerHTML = html;
            return html.includes("card-evento");
        }
        catch (error) {
            console.error(error);

            tablaEventos.innerHTML = `
                <div class="alert alert-danger mt-3">
                    ${mensajeError}
                </div>
            `;
            return false;
        }
    }


    // Filtro: tipo de evento
    const filtroTipoEvento =
        document.getElementById("filtroTipoEvento");

    filtroTipoEvento.addEventListener("change", () => {
        limpiarSeleccionesMenosActual(filtroTipoEvento);
        if (filtroTipoEvento.value !== "0") 
        {
            filtrarEventos(
                "idTipoEvento",
                filtroTipoEvento.value,
                "No se pudieron cargar los eventos por tipo."
            );
        }
    });
     // Filtro: provincia
    filtroProvincia.addEventListener("change", async () => {

        limpiarSeleccionesMenosActual(filtroProvincia);
            if (filtroProvincia.value !== "0") 
            {
                const hayEventos = await filtrarEventos(
                    "provincia",
                    filtroProvincia.value,
                    "No se pudieron cargar los eventos por provincia."
                );

                if (filtroProvincia.value !== "" && hayEventos) {

                    await cargarLocalidades(filtroProvincia.value);

                } else {

                    filtroLocalidad.disabled = true;

                    filtroLocalidad.innerHTML = `
                        <option value="">
                            Seleccione una provincia
                        </option>
                    `;
                }
        }
    });
      // Filtro: tipo de evento
    const filtroLocalidad =
        document.getElementById("filtroLocalidad");

    filtroLocalidad.addEventListener("change", () => {
        limpiarSeleccionesMenosActual(filtroLocalidad);
        filtrarEventos(
            "localidad",
            filtroLocalidad.value,
            "No se pudieron cargar los eventos por localidad."
        );
    });
    async function cargarLocalidades(provincia) {

        const filtroLocalidad =
            document.getElementById("filtroLocalidad");

        filtroLocalidad.innerHTML = "";

        if (provincia === "") {

            filtroLocalidad.disabled = true;

            filtroLocalidad.innerHTML = `
                <option value="">
                    Seleccione una provincia
                </option>
            `;

            return;
        }

        try {

            const respuesta =
                await fetch(`/Home/ObtenerLocalidades?provincia=${encodeURIComponent(provincia)}`);

            if (!respuesta.ok) {
                throw new Error("No se pudieron cargar las localidades.");
            }

            const localidades = await respuesta.json();

            filtroLocalidad.disabled = false;

            filtroLocalidad.innerHTML = `
                <option value="">
                    Todas
                </option>
            `;

            localidades.forEach(localidad => {

                const option = document.createElement("option");

                option.value = localidad.nombre;
                option.textContent = localidad.nombre;

                filtroLocalidad.appendChild(option);
            });

        }
        catch (error) {

            console.error(error);

            filtroLocalidad.disabled = true;

            filtroLocalidad.innerHTML = `
                <option value="">
                    No se pudieron cargar las localidades
                </option>
            `;
        }
    }
    function limpiarSeleccionesMenosActual(filtro) {
        if (filtro !== filtroTipoEvento) {
            filtroTipoEvento.value = 0;
        }
        if (filtro !== filtroProvincia) {
            filtroProvincia.value = 0;
        }
        if (filtro !== filtroLocalidad) {

        filtroLocalidad.disabled = true;

        filtroLocalidad.innerHTML = `
            <option value="">
                Seleccione una provincia
            </option>
        `;
    }
    }

});


    

