document
.getElementById("provincia")
.addEventListener("change", async function () {

    const provincia = this.value;

    const response =
        await fetch(`/Evento/ObtenerLocalidades?provincia=${encodeURIComponent(provincia)}`);

    const localidades =
        await response.json();

    const select =
        document.getElementById("ciudad");

    select.innerHTML = "";

    localidades.forEach(localidad => {

        const option =
            document.createElement("option");

        option.value = localidad.nombre;
        option.textContent = localidad.nombre;

        select.appendChild(option);
    });
});