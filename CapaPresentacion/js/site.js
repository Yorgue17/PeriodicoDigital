// Confirmación de eliminación
function confirmarEliminacion(mensaje) {
    return confirm(mensaje || '¿Está seguro que desea eliminar este registro?');
}

// Ocultar mensajes automáticamente después de 4 segundos
window.onload = function () {
    setTimeout(function () {
        var alertas = document.querySelectorAll('.alert');
        alertas.forEach(function (alerta) {
            alerta.style.transition = 'opacity 0.5s';
            alerta.style.opacity = '0';
            setTimeout(function () {
                alerta.style.display = 'none';
            }, 500);
        });
    }, 4000);
};