const textareaDescripcion = document.getElementById("descripcionEvento");
const contadorDescripcion = document.getElementById("contadorDescripcion");

function actualizarContadorDescripcion() {
    contadorDescripcion.textContent = textareaDescripcion.value.length;
}

textareaDescripcion.addEventListener("input", actualizarContadorDescripcion);
//Reglas Ingreso
const textareaReglasIngreso = document.getElementById("reglasIngreso");
const contadorReglasIngreso = document.getElementById("contadorReglasIngreso");

function actualizarContadorReglasIngreso() {
    contadorReglasIngreso.textContent = textareaReglasIngreso.value.length;
}

textareaReglasIngreso.addEventListener("input", actualizarContadorReglasIngreso);
//Accesibilidad
const textareaAccesibilidad = document.getElementById("accesibilidad");
const contadorAccesibilidad = document.getElementById("contadorAccesibilidad");

function actualizarContadorAccesibilidad() {
    contadorAccesibilidad.textContent = textareaAccesibilidad.value.length;
}

textareaAccesibilidad.addEventListener("input", actualizarContadorAccesibilidad);
// Informacion Entradas
const textareaLugarVenta = document.getElementById("lugarVenta");
const contadorLugarVenta = document.getElementById("contadorLugarVenta");

function actualizarContadorLugarVenta() {
    contadorLugarVenta.textContent = textareaLugarVenta.value.length;
}

textareaLugarVenta.addEventListener("input", actualizarContadorLugarVenta);
// Informacion Contacto
const textareaInformacionContacto = document.getElementById("informacionContacto");
const contadorInformacionContacto = document.getElementById("contadorInformacionContacto");

function actualizarContadorInformacionContacto() {
    contadorInformacionContacto.textContent = textareaInformacionContacto.value.length;
}

textareaInformacionContacto.addEventListener("input", actualizarContadorInformacionContacto);
// sitio web
const textareaSitioWeb = document.getElementById("sitioWeb");
const contadorSitioWeb = document.getElementById("contadorSitioWeb");

function actualizarContadorSitioWeb() {
    contadorSitioWeb.textContent = textareaSitioWeb.value.length;
}

textareaSitioWeb.addEventListener("input", actualizarContadorSitioWeb);
// redes sociales
const textareaRedesSociales = document.getElementById("redesSociales");
const contadorRedesSociales = document.getElementById("contadorRedesSociales");

function actualizarContadorRedesSociales() {
    contadorRedesSociales.textContent = textareaRedesSociales.value.length;
}

textareaRedesSociales.addEventListener("input", actualizarContadorRedesSociales);
// nombre lugar
const textareaNombreLugar = document.getElementById("nombreLugar");
const contadorNombreLugar = document.getElementById("contadorNombreLugar");

function actualizarContadorNombreLugar() {
    contadorNombreLugar.textContent = textareaNombreLugar.value.length;
}

textareaNombreLugar.addEventListener("input", actualizarContadorNombreLugar);
// direccion
const textareaDireccion = document.getElementById("direccion");
const contadorDireccion = document.getElementById("contadorDireccion");

function actualizarContadorDireccion() {
    contadorDireccion.textContent = textareaDireccion.value.length;
}

textareaDireccion.addEventListener("input", actualizarContadorDireccion);


// Inicializar al cargar la página
actualizarContadorDescripcion();
actualizarContadorReglasIngreso();
actualizarContadorAccesibilidad();
actualizarContadorInformacionContacto();
actualizarContadorLugarVenta();
actualizarContadorSitioWeb();
actualizarContadorRedesSociales();
actualizarContadorNombreLugar();
actualizarContadorDireccion();