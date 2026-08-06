function actualizarDatosGeneralesPreview(resultado, formulario) {

    actualizarDatosGenerales(resultado);

    toggleFormulario(formulario.id);
}
function actualizarDatosGenerales(resultado) {
    console.log("Actualizando datos generales del evento en la vista previa:", resultado);
    // Título
    document.getElementById("preViewTitulo").textContent =
        resultado.datos.titulo || "No Publicado";
    // enlace
    document.getElementById("preViewEnlaceEvento").textContent =
        resultado.enlaceEvento || "No Publicado";
    // Tipo de evento
    document.getElementById("preViewTipo").textContent =
        resultado.datos.tipoEvento || "No Publicado";

    // Fecha

    if (resultado.datos.fechaEvento) {

        const fecha = new Date(resultado.datos.fechaEvento);

        document.getElementById("preViewFecha").textContent =
        fecha.toLocaleDateString("es-AR");
    }

    // Hora

    document.getElementById("preViewHora").textContent =
        resultado.datos.horaEvento || "No Publicado";

    // Precio

    document.getElementById("preViewPrecio").textContent =
        resultado.datos.precioEntrada
            ? "$ " + Number(resultado.datos.precioEntrada).toLocaleString("es-AR", {
                minimumFractionDigits: 0,
                maximumFractionDigits: 2
            })
            : "No Publicado";
    document.getElementById("preViewPrecio2").textContent =
        resultado.datos.precioEntrada
            ? "Precio:$ " + Number(resultado.datos.precioEntrada).toLocaleString("es-AR", {
                minimumFractionDigits: 0,
                maximumFractionDigits: 2
            })
            : "No Publicado";  
    //enlace del evento
    document.getElementById("preViewEnlaceEvento").textContent =
        resultado.enlaceEvento || "No Publicado";              
}
function actualizarDescripcionPreview(resultado, formulario) {
    document.getElementById("preViewDescripcion").innerHTML =
        resultado.datos.descripcion || "Aquí aparecerá la descripción completa del evento.";
    toggleFormulario(formulario.id);
}
function actualizarReglasIngresoPreview(resultado, formulario) {
    document.getElementById("preViewReglasIngreso").innerHTML =
        resultado.datos.reglasIngreso || "Aquí aparecerán las reglas de entrada de su evento.";
    toggleFormulario(formulario.id);
}
function actualizarAccesibilidadPreview(resultado, formulario) {
    document.getElementById("preViewAccesibilidad").innerHTML =
        resultado.datos.accesibilidad || "Aquí aparecerán las comodidades de acceso al evento.";
    toggleFormulario(formulario.id);
}
function actualizarInformacionEntradasPreview(resultado, formulario) {
    document.getElementById("preViewLugarVenta").innerHTML =
        resultado.datos.lugarVenta || "Aquí aparecerá la información de entradas de su evento.";
    document.getElementById("preViewPrecio").textContent =
        resultado.datos.precioEntrada
            ? "$ " + Number(resultado.datos.precioEntrada).toLocaleString("es-AR", {
                minimumFractionDigits: 0,
                maximumFractionDigits: 2
            })
            : "No Publicado";
    document.getElementById("preViewPrecio2").textContent =
        resultado.datos.precioEntrada
            ? "Precio:$ " + Number(resultado.datos.precioEntrada).toLocaleString("es-AR", {
                minimumFractionDigits: 0,
                maximumFractionDigits: 2
            })
            : "No Publicado";      
    toggleFormulario(formulario.id);
}
function actualizarContactoEventoPreview(resultado, formulario) {
    document.getElementById("preViewInformacionContacto").innerHTML =
        resultado.datos.informacionContacto || "Aquí aparecerá la información de contacto de su evento.";
    document.getElementById("preViewSitioWeb").textContent =
        resultado.datos.sitioWeb || "No Publicado";
    document.getElementById("preViewRedesSociales").textContent =
        resultado.datos.redesSociales || "No Publicado";
    toggleFormulario(formulario.id);
}
function actualizarUbicacionPreview(resultado, formulario) {
    document.getElementById("preViewNombreLugar").innerHTML =
        resultado.datos.nombreLugar || "Aquí aparecerá la ubicación de su evento.";
    document.getElementById("preViewDireccion").innerHTML =
        resultado.datos.direccion || "Aquí aparecerá la dirección de su evento.";
    document.getElementById("preViewProvincia").innerHTML =
        resultado.datos.provincia || "Aquí aparecerá la provincia de su evento.";
    document.getElementById("preViewCiudad").innerHTML =
        resultado.datos.ciudad || "Aquí aparecerá la ciudad de su evento.";
    document.getElementById("preViewPais").innerHTML =
        resultado.datos.pais || "Aquí aparecerá el país de su evento.";
    document.getElementById("preViewIdUbicacion").value =
        resultado.datos.idUbicacion;        
    toggleFormulario(formulario.id);
}