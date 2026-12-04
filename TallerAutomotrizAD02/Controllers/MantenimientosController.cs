using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using TallerAutomotrizAD02.Models;
using TallerAutomotrizAD02.Services;

namespace TallerAutomotrizAD02.Controllers
{
    // Capa de presentación: recibe la petición, llama al servicio y elige la vista.
    public class MantenimientosController(MantenimientoService service, ILogger<MantenimientosController> logger) : Controller
    {
        // Panel de Administración (admin.html del AD01).
        public IActionResult Index() => View(service.Listar());

        // Mis Mantenimientos (usuario.html del AD01). La tabla se llena con PorCliente.
        public IActionResult MisMantenimientos() => View();

        // shortcut: la sesión del AD01 vive en el navegador, así que el correo llega por la URL; con login en el servidor se tomaría del usuario autenticado.
        public IActionResult PorCliente(string correo) =>
            Json(service.ListarPorCorreo(correo ?? "").Select(m => new
            {
                id = m.Codigo,
                vehiculo = $"{m.Placa} - {m.Marca} {m.Modelo}",
                servicio = m.TipoNombre,
                fecha = m.Fecha?.ToString("yyyy-MM-dd"),
                hora = m.Hora?.ToString(@"hh\:mm"),
                estado = m.Estado
            }));

        // Solicitud de Mantenimiento (solicitud.html del AD01).
        // servicio: viene de las tarjetas de Inicio/Servicios para preseleccionarlo.
        public IActionResult Create(string? servicio)
        {
            CargarCombos();
            return View("Form", new Mantenimiento
            {
                IdTipoMantenimiento = service.Tipos().FirstOrDefault(t => t.Nombre == servicio)?.Id
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Create(Mantenimiento m)
        {
            m.Id = 0;
            m.Estado = "Pendiente"; // toda solicitud nueva empieza pendiente
            return Guardar(m, esNuevo: true, () =>
            {
                m.Id = service.Crear(m);
                TempData["Exito"] = $"Solicitud {m.Codigo} registrada. El administrador la revisará pronto.";
                return RedirectToAction(nameof(Create));
            });
        }

        public IActionResult Edit(int id)
        {
            var m = service.Obtener(id);
            if (m is null)
            {
                TempData["Error"] = "El mantenimiento no existe.";
                return RedirectToAction(nameof(Index));
            }
            CargarCombos();
            return View("Form", m);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Mantenimiento m)
        {
            m.Id = id;
            return Guardar(m, esNuevo: false, () =>
            {
                if (!service.Editar(m))
                {
                    TempData["Error"] = "El mantenimiento no existe.";
                    return RedirectToAction(nameof(Index));
                }
                TempData["Exito"] = $"{m.Codigo} fue actualizada.";
                return RedirectToAction(nameof(Index));
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (service.Eliminar(id)) TempData["Exito"] = $"MANT-{id} fue eliminada.";
            else TempData["Error"] = "El mantenimiento no existe o ya fue eliminado.";
            return RedirectToAction(nameof(Index));
        }

        private IActionResult Guardar(Mantenimiento m, bool esNuevo, Func<IActionResult> operacion)
        {
            foreach (var (campo, mensaje) in service.Validar(m, esNuevo))
                ModelState.AddModelError(campo, mensaje);

            if (ModelState.IsValid)
            {
                try
                {
                    return operacion();
                }
                catch (SqlException ex)
                {
                    logger.LogError(ex, "Error al guardar mantenimiento");
                    ModelState.AddModelError("", "No se pudo guardar en la base de datos. Verifique los datos e intente de nuevo.");
                }
            }

            CargarCombos(); // repoblar catálogos al volver a mostrar el formulario con errores
            return View("Form", m);
        }

        private void CargarCombos()
        {
            ViewBag.Vehiculos = service.Vehiculos(); // lista completa: el formulario muestra marca, modelo y año de la placa elegida
            ViewBag.Tipos = new SelectList(service.Tipos(), "Id", "Nombre");
        }
    }
}
