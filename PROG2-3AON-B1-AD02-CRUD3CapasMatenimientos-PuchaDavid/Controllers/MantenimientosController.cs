using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PROG2_3AON_B1_AD02_CRUD3CapasMatenimientos_PuchaDavid.Models;
using PROG2_3AON_B1_AD02_CRUD3CapasMatenimientos_PuchaDavid.Servicios;

namespace PROG2_3AON_B1_AD02_CRUD3CapasMatenimientos_PuchaDavid.Controllers
{
    public class MantenimientosController : Controller
    {
        private readonly MantenimientoServicio _servicio;

        public MantenimientosController(MantenimientoServicio servicio)
        {
            _servicio = servicio;
        }

        private void CargarCombos(int? idVehiculoSeleccionado = null, int? idTipoSeleccionado = null)
        {
            var vehiculos = _servicio.ObtenerVehiculos()
                .Select(v => new { v.Id, Texto = $"{v.Placa} - {v.Marca} {v.Modelo}" });

            ViewBag.Vehiculos = new SelectList(vehiculos, "Id", "Texto", idVehiculoSeleccionado);
            ViewBag.TiposMantenimiento = new SelectList(_servicio.ObtenerTiposMantenimiento(), "Id", "Nombre", idTipoSeleccionado);
        }

    
        public IActionResult Index()
        {
            var lista = _servicio.Listar();
            return View(lista);
        }

     
        public IActionResult Crear()
        {
            CargarCombos();
            return View(new Mantenimiento());
        }

    
        [HttpPost]
        public IActionResult Crear(Mantenimiento modelo)
        {
            if (!ModelState.IsValid)
            {
                CargarCombos(modelo.IdVehiculo, modelo.IdTipoMantenimiento);
                return View(modelo);
            }

            var resultado = _servicio.Crear(modelo);
            if (!resultado.exito)
            {
                ViewBag.Error = resultado.mensaje;
                CargarCombos(modelo.IdVehiculo, modelo.IdTipoMantenimiento);
                return View(modelo);
            }

            TempData["Exito"] = resultado.mensaje;
            return RedirectToAction(nameof(Index));
        }

     
        public IActionResult Editar(int id)
        {
            var mantenimiento = _servicio.ObtenerPorId(id);
            if (mantenimiento == null)
            {
                TempData["Error"] = "El mantenimiento no existe.";
                return RedirectToAction(nameof(Index));
            }

            CargarCombos(mantenimiento.IdVehiculo, mantenimiento.IdTipoMantenimiento);
            return View(mantenimiento);
        }

   
        [HttpPost]
        public IActionResult Editar(Mantenimiento modelo)
        {
            if (!ModelState.IsValid)
            {
                CargarCombos(modelo.IdVehiculo, modelo.IdTipoMantenimiento);
                return View(modelo);
            }

            var resultado = _servicio.Editar(modelo);
            if (!resultado.exito)
            {
                ViewBag.Error = resultado.mensaje;
                CargarCombos(modelo.IdVehiculo, modelo.IdTipoMantenimiento);
                return View(modelo);
            }

            TempData["Exito"] = resultado.mensaje;
            return RedirectToAction(nameof(Index));
        }

        
        [HttpPost]
        public IActionResult CambiarEstado(int id, string estado)
        {
            _servicio.CambiarEstado(id, estado);
            TempData["Exito"] = "Estado actualizado.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Eliminar(int id)
        {
            _servicio.Eliminar(id);
            TempData["Exito"] = "Mantenimiento eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}