namespace PROG2_3AON_B1_AD02_CRUD3CapasMatenimientos_PuchaDavid.Models
{
    public class Vehiculo
    {
        public int Id { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int Anio { get; set; }
        public int Kilometraje { get; set; }
    }
}