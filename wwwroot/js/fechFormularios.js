
document.addEventListener("DOMContentLoaded", () => {
const formEstadoEvento = document.getElementById("formEstadoEvento");
const elementoModal = document.getElementById("modalConfirmarEliminacion");
const botonConfirmar = document.getElementById("confirmarEliminacion");

let eliminacionConfirmada = false;

const modalConfirmacion = elementoModal
    ? bootstrap.Modal.getOrCreateInstance(elementoModal)
    : null;    
 const forms = document.querySelectorAll("form[data-fetch='true']");
    forms.forEach(form => {
        
        form.addEventListener("submit", async function (e) {
             console.log("Submit interceptado:", this.id);
              // Confirmar antes de eliminar el evento
            if (
                this.id === "formEstadoEvento" &&
                this.querySelector("[name='estadoEvento']").value === "Eliminado" &&
                !eliminacionConfirmada
            ) {
                e.preventDefault();
                modalConfirmacion.show();
                return;
            }

            // La confirmación ya fue aceptada
            if (this.id === "formEstadoEvento") {
                eliminacionConfirmada = false;
            }

            e.preventDefault();

            limpiarErrores(this);

            const formData = new FormData(this);

            try {
                console.log("1. Antes del fetch");
                const response = await fetch(this.action, {
                    method: this.method,
                    body: formData
                });

                const resultado = await response.json();
                if (response.ok) {
                    mostrarToast(resultado.mensaje, true);
                const nombreFuncion = this.dataset.success;
                if (nombreFuncion && typeof window[nombreFuncion] === "function") {
                    window[nombreFuncion](resultado, this);
                }

                    return;
                }

                if (resultado.errores) {
                     console.log(resultado.errores);
                    mostrarErrores(this, resultado.errores);
                    return;
                }

                if (resultado.mensaje) {
                    console.log(resultado.mensaje);
                    alert(resultado.mensaje);
                }

            } catch(error) {
                 console.log("Entró al catch");
                console.dir(error);
                alert("Ocurrió un error inesperado.");
            }

        });

    });
    if (formEstadoEvento && botonConfirmar && modalConfirmacion) {

            botonConfirmar.addEventListener("click", function () {
                eliminacionConfirmada = true;
                modalConfirmacion.hide();
            });

            elementoModal.addEventListener("hidden.bs.modal", function () {
                if (eliminacionConfirmada) {
                    formEstadoEvento.requestSubmit();
                }
            });
        }

});

function limpiarErrores(formulario) {

    formulario.querySelectorAll(".campo-error").forEach(span => {
        span.textContent = "";
    });

    formulario.querySelectorAll(".is-invalid").forEach(control => {
        control.classList.remove("is-invalid");
    });

}

function mostrarErrores(formulario, errores) {

    for (const campo in errores) {

        const input = formulario.querySelector(`[name='${campo}']`);
        const span = formulario.querySelector(`[data-for='${campo}']`);

        if (input) {
            input.classList.add("is-invalid");
        }

        if (span) {
            span.textContent = errores[campo][0];
        }

    }

}