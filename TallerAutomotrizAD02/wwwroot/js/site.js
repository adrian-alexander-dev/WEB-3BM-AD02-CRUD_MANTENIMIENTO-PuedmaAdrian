// Interacción visual del CRUD (los datos se guardan en SQL Server, no en el navegador).

// Mensajes de éxito/error que manda el servidor (como los Swal del AD01).
function mostrarMensaje(titulo, texto, icono) {
    if (window.Swal) Swal.fire(titulo, texto, icono);
    else alert(titulo + ": " + texto);
}

// Eliminar con confirmacion (igual que en el AD01).
document.querySelectorAll('form[data-confirm]').forEach(function (form) {
    form.addEventListener('submit', function (e) {
        e.preventDefault();
        if (!window.Swal) {
            if (confirm(form.dataset.confirm)) form.submit();
            return;
        }
        Swal.fire({
            title: form.dataset.confirm,
            text: "Esta acción no se puede deshacer",
            icon: "warning",
            showCancelButton: true,
            confirmButtonText: "Sí, eliminar",
            cancelButtonText: "Cancelar"
        }).then(function (resultado) {
            if (resultado.isConfirmed) form.submit();
        });
    });
});

// Buscador por placa o cliente.
let buscador = document.getElementById("buscador");
if (buscador != null) {
    buscador.addEventListener("input", function () {
        let texto = this.value.toLowerCase();
        document.querySelectorAll("#tabla-solicitudes tr").forEach(function (fila) {
            fila.style.display = fila.dataset.buscar.includes(texto) ? "" : "none";
        });
    });
}
