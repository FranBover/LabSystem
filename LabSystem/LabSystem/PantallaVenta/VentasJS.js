function mostrarModalDeudas() {

    const modal = document.getElementById("VentanaVerDeudas");
    const modalcont = document.getElementById("modal-containerVerDeudas");
    if (modal && modalcont) {
        modal.style.opacity = 1;
        modal.style.visibility = "visible";
        modalcont.style.visibility = "visible";
        modalcont.style.opacity = 1;
        modalcont.style.zIndex = 1000;
        modal.style.zIndex = 10001;
    } else {
        console.error("Modal or modal container not found");
    }
}

function cerarDeudas() {
    const modal = document.getElementById("VentanaVerDeudas");
    const modalcont = document.getElementById("modal-containerVerDeudas");
    modal.style.opacity = 0;
    modal.style.visibility = "hidden";
    modalcont.style.visibility = "hidden";
    modalcont.style.zIndex = 0;
}

function Buscarid(event) {
    var tecla = event.key;
    const boton = document.getElementById('btnBuscarPedido');
    if (tecla === 'Enter') {
        boton.click();
    }
}

function isNumberKeyPress(evt) {
    var charCode = (evt.which) ? evt.which : evt.keyCode;
    if (charCode > 31 && (charCode < 48 || charCode > 57)) {
        return false; // Solo permite números
    }
    return true; // Permite la entrada
}

function isNumberKey(evt) {
    var charCode = (evt.which) ? evt.which : evt.keyCode;
    var input = evt.target.value;

    // Permite números (0-9), la coma decimal (,) y la tecla de retroceso (8)
    if ((charCode > 31 && (charCode < 48 || charCode > 57)) && charCode !== 44 && charCode !== 8) {
        return false; // Solo permite números y la coma decimal
    }

    // Permite solo una coma decimal
    if (charCode === 44 && input.indexOf(',') !== -1) {
        return false; // Solo permite una coma decimal
    }

    // Permite solo dos números después de la coma
    if (charCode === 44 || charCode === 8) { // Permitir la coma o retroceso
        return true;
    }

    var parts = input.split(',');
    if (parts.length > 1 && parts[1].length >= 2) {
        return false; // No permite más de dos dígitos después de la coma
    }

    return true; // Permite la entrada
}


const deshabiliarCampos = document.querySelectorAll('.Deshabilitar');
deshabiliarCampos.forEach(campo => {
    campo.disabled = true;
});

const ocultarCampos = document.querySelectorAll('.Ocultar');
ocultarCampos.forEach(campo => {
    campo.disabled = true;
    campo.style.display = 'none';
});