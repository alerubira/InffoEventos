function mostrarFormulario(idFormulario) {
    document
        .getElementById(idFormulario)
        .classList.remove("invisible");
}

function ocultarFormulario(idFormulario) {
    const formulario =
        document.getElementById(idFormulario);

    formulario.classList.add("invisible");

    const input =
        formulario.querySelector("input[type='file']");

    if (input) {
        input.value = "";
    }
}