document.addEventListener("DOMContentLoaded", () => {

    inicializarSeleccionTipoPago();
    inicializarPromociones();

});
function inicializarPromociones() {

    document
        .getElementById("btnAplicarPromocion")
        .addEventListener("click", aplicarPromocion);

}

function inicializarSeleccionTipoPago() {

    document.querySelectorAll(".card-tipo-pago").forEach(card => {

        card.addEventListener("click", () => {

            document.querySelectorAll(".card-tipo-pago")
                .forEach(c => c.classList.remove("seleccionada"));

            card.classList.add("seleccionada");

            const id = card.dataset.id;
            const precio = Number(card.dataset.precio);

            document.getElementById("idTipoPago").value = id;

            document.getElementById("importeOriginal").value = precio;
            document.getElementById("importeOriginalVisible").value = precio;

            document.getElementById("importeFinal").value = precio;

            document.getElementById("importeDescuento").value = 0;
            document.getElementById("importeDescuentoVisible").value = "$ 0,00";

            document.getElementById("formPago").style.display = "block";

        });

    });

}

async function aplicarPromocion() {

    const codigo = document.getElementById("CodigoPromocion").value.trim();
    const importeOriginal = parseFloat(document.getElementById("importeOriginalVisible").value);

    try {

        const response = await fetch("/Api/Promocion/BuscarPromocionAplicada", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                codigo: codigo,
                importeOriginal: importeOriginal
            })
        });
        if (!response.ok) {
            throw new Error("No fue posible validar la promoción.");
        }

        const resultado = await response.json();

          if (!resultado.exito) {

            document.getElementById("mensajePromocion").className = "form-text text-danger";
            document.getElementById("mensajePromocion").textContent = resultado.mensaje;

            return;
        }
        actualizarImportes(resultado);

        document.getElementById("mensajePromocion").className = "form-text text-success";
        document.getElementById("mensajePromocion").textContent = "Promoción aplicada correctamente.";

    } catch (error) {
        document.getElementById("mensajePromocion").className = "form-text text-danger";
        document.getElementById("mensajePromocion").textContent = error.message;
    }
}
function actualizarImportes(resultado) {
    document.getElementById("idPromocion").value = resultado.idPromocion;

    document.getElementById("importeOriginal").value = resultado.importeOriginal;
    document.getElementById("importeOriginalVisible").value = resultado.importeOriginal.toFixed(2);

    document.getElementById("importeDescuento").value = resultado.importeDescuento;

    document.getElementById("importeDescuentoVisible").value =
        resultado.importeDescuento.toLocaleString("es-AR", {
            style: "currency",
            currency: "ARS"
        });

    document.getElementById("importeFinal").value = resultado.importeFinal.toFixed(2);
    document.getElementById("CodigoPromocion").readOnly = true;
    document.getElementById("btnAplicarPromocion").disabled = true;
}

function mostrarMensajePromocion() {

}