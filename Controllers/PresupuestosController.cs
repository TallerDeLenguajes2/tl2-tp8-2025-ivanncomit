using Microsoft.AspNetCore.Mvc;
using TPTDL2.Models;
using TPTDL2.Repositorys;

namespace TPTDL2.Controllers
{
    public class PresupuestosController : Controller
    {
        private PresupuestoRepository presupuestoRepository;

        public PresupuestosController()
        {
            presupuestoRepository = new PresupuestoRepository();
        }

        public IActionResult Index()
        {
            var lista = presupuestoRepository.ListarPresupuestos();
            return View(lista);
        }
        
        public IActionResult Details(int id)
        {
            var presupuesto = presupuestoRepository.ObtenerPresupuestoID(id);
            
            if (presupuesto == null)
            {
                return NotFound();
            }
            return View(presupuesto);
        }
    }
}