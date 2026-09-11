document.addEventListener("DOMContentLoaded", () => {

    const filtroDenuncia = document.getElementById("filtroDenuncia");
    const tablaDenuncias = document.getElementById("tablaDenuncias");

    filtroDenuncia.addEventListener("change", async () => {

        const activa = filtroDenuncia.value;

        const url = activa === ""
            ? "/Denuncia/Filtrar"
            : `/Denuncia/Filtrar?activa=${activa}`;

        try {
            const respuesta = await fetch(url);

            if (!respuesta.ok) {
                throw new Error("No se pudo obtener las denuncias.");
            }

            const html = await respuesta.text();

            tablaDenuncias.innerHTML = html;
        }
        catch (error) {
            console.error(error);

            tablaDenuncias.innerHTML = `
                <div class="alert alert-danger mt-3">
                    No se pudieron cargar las denuncias.
                </div>
            `;
        }
    });
});