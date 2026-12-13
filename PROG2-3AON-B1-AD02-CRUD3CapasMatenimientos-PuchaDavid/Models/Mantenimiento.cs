using System.ComponentModel.DataAnnotations;

namespace PROG2_3AON_B1_AD02_CRUD3CapasMatenimientos_PuchaDavid.Models
{
    public class Mantenimiento
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Seleccione un vehículo.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un vehículo válido.")]
        public int IdVehiculo { get; set; }

        [Required(ErrorMessage = "Seleccione un tipo de mantenimiento.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un tipo de mantenimiento válido.")]
        public int IdTipoMantenimiento { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria.")]
        public DateTime Fecha { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "La hora es obligatoria.")]
        public TimeSpan Hora { get; set; } = new TimeSpan(9, 0, 0);

        [Required(ErrorMessage = "El kilometraje es obligatorio.")]
        [Range(0, int.MaxValue, ErrorMessage = "El kilometraje no puede ser negativo.")]
        public int Kilometraje { get; set; }

        [Required(ErrorMessage = "Seleccione el estado.")]
        public string Estado { get; set; } = "Pendiente";

        public string? Observaciones { get; set; }

        // Propiedades auxiliares para mostrar Placa y Nombre en el listado (JOIN)
        public string? PlacaVehiculo { get; set; }
        public string? NombreTipoMantenimiento { get; set; }
    }
}