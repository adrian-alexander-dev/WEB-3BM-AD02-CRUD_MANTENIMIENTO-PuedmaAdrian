using System.ComponentModel.DataAnnotations;

namespace TallerAutomotrizAD02.Models
{
    public class Mantenimiento
    {
        public static readonly string[] Estados = ["Pendiente", "En revisión", "En proceso", "Finalizado", "Cancelado"];
        public static readonly string[] Atenciones = ["Normal", "Urgente"];
        public static readonly string[] Adicionales = ["Lavado", "Revisión de llantas", "Cambio de filtro de aire"];

        public int Id { get; set; }

        // Código que se mostraba en el AD01 (MANT-101, MANT-102, ...).
        public string Codigo => $"MANT-{Id}";

        [Required(ErrorMessage = "Ingrese el nombre completo.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Ingrese el nombre completo.")]
        public string? ClienteNombre { get; set; }

        [Required(ErrorMessage = "Ingrese el correo.")]
        [EmailAddress(ErrorMessage = "Correo inválido.")]
        [StringLength(100)]
        public string? ClienteCorreo { get; set; }

        [Required(ErrorMessage = "Ingrese el teléfono.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "El teléfono debe tener 10 dígitos.")]
        public string? ClienteTelefono { get; set; }

        [Required(ErrorMessage = "Seleccione el tipo de atención.")]
        public string Atencion { get; set; } = "Normal";

        public List<string> ServiciosAdicionales { get; set; } = [];

        [Required(ErrorMessage = "Seleccione un vehículo.")]
        [Display(Name = "Vehículo")]
        public int? IdVehiculo { get; set; }

        [Required(ErrorMessage = "Seleccione un tipo de mantenimiento.")]
        [Display(Name = "Tipo de mantenimiento")]
        public int? IdTipoMantenimiento { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime? Fecha { get; set; }

        [Required(ErrorMessage = "La hora es obligatoria.")]
        [DataType(DataType.Time)]
        public TimeSpan? Hora { get; set; }

        [Required(ErrorMessage = "El kilometraje es obligatorio.")]
        [Range(0, 2_000_000, ErrorMessage = "El kilometraje debe estar entre 0 y 2.000.000.")]
        public int? Kilometraje { get; set; }

        // Al registrar siempre es "Pendiente"; se cambia con los radio buttons al editar.
        [Required(ErrorMessage = "Seleccione un estado.")]
        public string Estado { get; set; } = "Pendiente";

        [StringLength(500, ErrorMessage = "Máximo 500 caracteres.")]
        public string? Observaciones { get; set; }

        // Solo lectura: se llenan con el JOIN del listado.
        public string? Placa { get; set; }
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public string? TipoNombre { get; set; }
    }
}
