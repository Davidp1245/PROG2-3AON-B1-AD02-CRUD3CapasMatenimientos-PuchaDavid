using PROG2_3AON_B1_AD02_CRUD3CapasMatenimientos_PuchaDavid.Models;
using PROG2_3AON_B1_AD02_CRUD3CapasMatenimientos_PuchaDavid.Repositorios;

namespace PROG2_3AON_B1_AD02_CRUD3CapasMatenimientos_PuchaDavid.Servicios
{
    public class MantenimientoServicio
    {
        private readonly MantenimientoRepositorio _repo;

        public MantenimientoServicio(MantenimientoRepositorio repo)
        {
            _repo = repo;
        }

        public List<Vehiculo> ObtenerVehiculos() => _repo.ObtenerVehiculos();
        public List<TipoMantenimiento> ObtenerTiposMantenimiento() => _repo.ObtenerTiposMantenimiento();
        public List<Mantenimiento> Listar() => _repo.Listar();
        public Mantenimiento? ObtenerPorId(int id) => _repo.ObtenerPorId(id);

        public string? Validar(Mantenimiento m)
        {
            if (m.IdVehiculo <= 0 || !_repo.ExisteVehiculo(m.IdVehiculo))
                return "El vehículo seleccionado no existe en la base de datos.";

            if (m.IdTipoMantenimiento <= 0 || !_repo.ExisteTipoMantenimiento(m.IdTipoMantenimiento))
                return "El tipo de mantenimiento seleccionado no existe en la base de datos.";

            if (m.Fecha == default)
                return "Debe ingresar una fecha válida.";

            if (m.Hora == default)
                return "Debe ingresar una hora válida.";

            if (m.Kilometraje < 0)
                return "El kilometraje no puede ser negativo.";

            if (string.IsNullOrWhiteSpace(m.Estado))
                return "Debe seleccionar un estado para el mantenimiento.";

            return null;
        }

        public (bool exito, string mensaje) Crear(Mantenimiento m)
        {
            var error = Validar(m);
            if (error != null) return (false, error);

            _repo.Crear(m);
            return (true, "Mantenimiento registrado correctamente.");
        }

        public (bool exito, string mensaje) Editar(Mantenimiento m)
        {
            var error = Validar(m);
            if (error != null) return (false, error);

            _repo.Editar(m);
            return (true, "Mantenimiento actualizado correctamente.");
        }

        public void CambiarEstado(int id, string estado)
        {
            if (!string.IsNullOrWhiteSpace(estado))
                _repo.CambiarEstado(id, estado);
        }

        public void Eliminar(int id)
        {
            _repo.Eliminar(id);
        }
    }
}