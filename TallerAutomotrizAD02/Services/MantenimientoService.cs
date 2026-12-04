using TallerAutomotrizAD02.Data;
using TallerAutomotrizAD02.Models;

namespace TallerAutomotrizAD02.Services
{
    // Capa de negocio: reglas y validaciones del servidor antes de llamar al repositorio.
    public class MantenimientoService(MantenimientoRepository repo, CatalogoRepository catalogos)
    {
        // Horario de atención del taller (igual que en el AD01).
        private static readonly TimeSpan HoraApertura = new(8, 0, 0), HoraCierre = new(17, 0, 0);

        public List<Mantenimiento> Listar() => repo.Listar();
        public List<Mantenimiento> ListarPorCorreo(string correo) => repo.Listar(correo.Trim().ToLower());
        public Mantenimiento? Obtener(int id) => repo.ObtenerPorId(id);
        public List<Vehiculo> Vehiculos() => catalogos.ListarVehiculos();
        public List<TipoMantenimiento> Tipos() => catalogos.ListarTipos();

        // Devuelve errores como (campo, mensaje); lista vacía = válido.
        // esNuevo: al registrar no se permiten fechas pasadas (regla del AD01); al editar sí.
        public List<(string Campo, string Mensaje)> Validar(Mantenimiento m, bool esNuevo)
        {
            var errores = new List<(string, string)>();
            if (m.IdVehiculo is int v && !catalogos.ExisteVehiculo(v))
                errores.Add((nameof(m.IdVehiculo), "El vehículo seleccionado no existe."));
            if (m.IdTipoMantenimiento is int t && !catalogos.ExisteTipo(t))
                errores.Add((nameof(m.IdTipoMantenimiento), "El servicio seleccionado no existe."));
            if (m.Kilometraje < 0)
                errores.Add((nameof(m.Kilometraje), "Kilometraje inválido."));
            if (m.Fecha is DateTime f && esNuevo && f.Date < DateTime.Today)
                errores.Add((nameof(m.Fecha), "La fecha no puede ser anterior a hoy."));
            if (m.Fecha is DateTime f2 && (f2.Year < 2000 || f2 > DateTime.Today.AddYears(1)))
                errores.Add((nameof(m.Fecha), "La fecha no es válida."));
            if (m.Hora is TimeSpan h && (h < HoraApertura || h > HoraCierre))
                errores.Add((nameof(m.Hora), "La hora debe estar entre 08:00 y 17:00."));
            if (!Mantenimiento.Atenciones.Contains(m.Atencion))
                errores.Add((nameof(m.Atencion), "Seleccione el tipo de atención."));
            if (!Mantenimiento.Estados.Contains(m.Estado))
                errores.Add((nameof(m.Estado), "El estado no es válido."));
            if (m.ServiciosAdicionales.Any(s => !Mantenimiento.Adicionales.Contains(s)))
                errores.Add((nameof(m.ServiciosAdicionales), "Servicio adicional no válido."));
            return errores;
        }

        public int Crear(Mantenimiento m) => repo.Insertar(m);
        public bool Editar(Mantenimiento m) => repo.Actualizar(m);
        public bool Eliminar(int id) => repo.Eliminar(id);
    }
}
