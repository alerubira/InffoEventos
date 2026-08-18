 document.addEventListener("DOMContentLoaded", function () {

    const requiereFactura = document.getElementById("requiereFactura");
    const datosFacturacion = document.getElementById("datosFacturacion");

    function actualizarDatosFacturacion() {

        if (requiereFactura.checked) {
            datosFacturacion.style.display = "block";
        } else {
            datosFacturacion.style.display = "none";
        }
    }

    requiereFactura.addEventListener("change", actualizarDatosFacturacion);

    actualizarDatosFacturacion();
});