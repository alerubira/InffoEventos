document
    .getElementById("provincia")
    .addEventListener("change", async function () {

        const provincia = this.value;

        const select = document.getElementById("ciudad");

        select.innerHTML = "";

        if (!provincia) {
            return;
        }

        try {

            const response =
                await fetch(
                    `/Evento/ObtenerLocalidades?provincia=${encodeURIComponent(provincia)}`
                );

            if (!response.ok) {
                throw new Error();
            }

            const localidades =
                await response.json();

            localidades.forEach(localidad => {

                const option =
                    document.createElement("option");

                option.value = localidad.nombre;
                option.textContent = localidad.nombre;

                select.appendChild(option);
            });

        } catch (error) {

            mostrarToast(
                "No se pudieron cargar las localidades. Intente nuevamente.",
                false
            );
        }
    });