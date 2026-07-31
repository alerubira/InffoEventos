
   function mostrarDetalle(elemento) {

        document.getElementById("offcanvasNombre").textContent =
            elemento.dataset.nombre;

        document.getElementById("offcanvasDatos").textContent =
            elemento.dataset.datos;

        const img = document.getElementById("offcanvasImagen");

        if (elemento.dataset.imagen) {
            img.src = elemento.dataset.imagen;
            img.style.display = "";
        }
        else {
            img.style.display = "none";
        }

        const offcanvas = new bootstrap.Offcanvas(
            document.getElementById("offcanvasAuspiciante"));

        offcanvas.show();
    }
