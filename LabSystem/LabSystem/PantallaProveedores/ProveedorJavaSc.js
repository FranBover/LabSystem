

//funcion para abrir la ventana modal Agregar Proveedor
function mostrarModal() {

    const modal = document.getElementById("VentanaUPD");
    const modalcont = document.getElementById("modal-container");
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



//funcion para ejecutar la busqueda apretando enter
function Buscar(event) {
    var tecla = event.key;

    // Obtiene el botón usando el ClientID generado por ASP.NET
    const boton = document.getElementById('<%= btnBuscar.ClientID %>');

    if (tecla === 'Enter') {
        event.preventDefault(); // Evita el comportamiento predeterminado de Enter

        if (boton) {
            boton.click(); // Simula un clic en el botón
        } else {
            console.error("El botón btnBuscar no se encontró en el DOM.");
        }
    }
}

function prevenirEnter(event) {
    var tecla = event.key;
    if (tecla === 'Enter') {
        event.preventDefault(); // Evita el comportamiento predeterminado de Enter
    }
}

function cerar() {
    const modal = document.getElementById("VentanaUPD");
    const modalcont = document.getElementById("modal-container");
    modal.style.opacity = 0;
    modal.style.visibility = "hidden";
    modalcont.style.visibility = "hidden";
    modalcont.style.zIndex = 0;
}

function isNumberKeyPress(evt) {

    var tecla = evt.key;
    if (tecla === 'Enter') {
        evt.preventDefault(); // Evita el comportamiento predeterminado de Enter
    }

    var charCode = (evt.which) ? evt.which : evt.keyCode;
    if (charCode > 31 && (charCode < 48 || charCode > 57)) {
        return false; // Solo permite números
    }
    return true; // Permite la entrada


}

function mostrarModalDesc() {

    const modal = document.getElementById("VentanaVerDescrpcion");
    const modalcont = document.getElementById("modal-containerVerDescrpcion");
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

function cerarDesc() {
    const modal = document.getElementById("VentanaVerDescrpcion");
    const modalcont = document.getElementById("modal-containerVerDescrpcion");
    modal.style.opacity = 0;
    modal.style.visibility = "hidden";
    modalcont.style.visibility = "hidden";
    modalcont.style.zIndex = 0;
}