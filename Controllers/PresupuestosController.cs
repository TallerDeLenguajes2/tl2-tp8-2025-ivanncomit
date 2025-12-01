using Microsoft.AspNetCore.Mvc;
using TPTDL2.Models;
using TPTDL2.Repositorys;
using TPTDL2.ViewModels;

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


        [HttpPost]
        public IActionResult Create(PresupuestoViewModel presupuestoVM)
        {
            // 1. Validación de seguridad
            if (!ModelState.IsValid)
            {
                return View(presupuestoVM);
            }

            // 2. Mapeo (ViewModel -> Modelo Real)
            var nuevoPresupuesto = new Presupuesto()
            {
                NombreDestinatario = presupuestoVM.NombreDestinatario,
                FechaCreacion = presupuestoVM.FechaCreacion
            };

            // 3. Guardar
            presupuestoRepository.CrearPresupuesto(nuevoPresupuesto);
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

            // Mapeo inverso (Modelo Real -> ViewModel) para mostrar los datos en pantalla
            var viewModel = new PresupuestoViewModel()
            {
                IdPresupuesto = presupuesto.IdPresupuesto,
                NombreDestinatario = presupuesto.NombreDestinatario,
                FechaCreacion = presupuesto.FechaCreacion
            };

            return View(viewModel);
        }

        // POST: Guarda los cambios del nombre
        [HttpPost]
        public IActionResult Edit(int id, PresupuestoViewModel presupuestoVM)
        {
            if (id != presupuestoVM.IdPresupuesto) return NotFound();

            // 1. Validación
            if (!ModelState.IsValid)
            {
                return View(presupuestoVM);
            }

            // 2. Guardar cambio de nombre (Solo actualizamos el nombre según el repositorio)
            presupuestoRepository.ModificarPresupuesto(id, presupuestoVM.NombreDestinatario);
            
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