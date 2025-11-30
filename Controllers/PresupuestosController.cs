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

            // ---------------------------------------------------------
        // ACCIONES DE CREACIÓN (CREATE)
        // ---------------------------------------------------------

        // GET: Muestra el formulario para crear el presupuesto (Solo encabezado)
        public IActionResult Create()
        {
            return View();
        }

        // POST: Guarda el presupuesto nuevo
        [HttpPost]
        public IActionResult Create(Presupuesto presupuesto)
        {
            // Forzamos la fecha actual al crear
            presupuesto.FechaCreacion = DateTime.Now;
            
            presupuestoRepository.CrearPresupuesto(presupuesto);
            return RedirectToAction(nameof(Index));
        }

        // ---------------------------------------------------------
        // ACCIONES DE EDICIÓN (EDIT)
        // ---------------------------------------------------------

        // GET: Muestra el formulario para editar el nombre del cliente
        public IActionResult Edit(int id)
        {
            var presupuesto = presupuestoRepository.ObtenerPresupuestoID(id);
            if (presupuesto == null) return NotFound();
            return View(presupuesto);
        }

        // POST: Guarda los cambios del nombre
        [HttpPost]
        public IActionResult Edit(int id, Presupuesto presupuesto)
        {
            if (id != presupuesto.IdPresupuesto) return NotFound();

            // Usamos el método nuevo que agregamos al repositorio
            presupuestoRepository.ModificarPresupuesto(id, presupuesto.NombreDestinatario);
            return RedirectToAction(nameof(Index));
        }

        // ---------------------------------------------------------
        // ACCIÓN EXTRA: AGREGAR PRODUCTO (Desde la vista Details)
        // ---------------------------------------------------------
        [HttpPost]
        public IActionResult AgregarProductoDetalle(int idPresupuesto, int idProducto, int cantidad)
        {
            presupuestoRepository.AgregarProdyCantidadID(idPresupuesto, idProducto, cantidad);
            // Volvemos a la vista de detalle para ver el producto agregado
            return RedirectToAction("Details", new { id = idPresupuesto });
        }

        // ---------------------------------------------------------
        // ACCIONES DE BORRADO (DELETE)
        // ---------------------------------------------------------

        // GET: Confirmar borrado
        public IActionResult Delete(int id)
        {
            var presupuesto = presupuestoRepository.ObtenerPresupuestoID(id);
            if (presupuesto == null) return NotFound();
            return View(presupuesto);
        }

        // POST: Borrar de verdad
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            presupuestoRepository.EliminarPresupuestoPorID(id);
            return RedirectToAction(nameof(Index));
        }
    }
}