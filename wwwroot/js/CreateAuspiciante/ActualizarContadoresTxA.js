// datos complementarios auspiciante
const textareaDatosComplementarios = document.getElementById("datosComplementarios");
const contadorDatosComplementarios = document.getElementById("contadorDatosComplementarios");

function actualizarContadorDatosComplementarios() {
    contadorDatosComplementarios.textContent = textareaDatosComplementarios.value.length;
}

textareaDatosComplementarios.addEventListener("input", actualizarContadorDatosComplementarios);
//nombre auspiciante/
const textareaNombreAuspiciante = document.getElementById("nombreAuspiciante");
const contadorNombreAuspiciante = document.getElementById("contadorNombreAuspiciante");

function actualizarContadorNombreAuspiciante() {
    contadorNombreAuspiciante.textContent = textareaNombreAuspiciante.value.length;
}

textareaNombreAuspiciante.addEventListener("input", actualizarContadorNombreAuspiciante);

// inicializar
actualizarContadorNombreAuspiciante();
actualizarContadorDatosComplementarios();