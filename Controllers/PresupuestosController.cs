using Microsoft.AspNetCore.Mvc;
using TPTDL2.Models;
using TPTDL2.Repositorys;
using TPTDL2.ViewModels;
using TPTDL2.Interfaces;
using Microsoft.AspNetCore.Mvc.Rendering; // Necesario para SelectList

namespace TPTDL2.Controllers
{
    public class PresupuestosController : Controller
    {
        private readonly IPresupuestoRepository presupuestoRepository;
        private readonly IProductoRepository productoRepository;
        private readonly IAuthenticationService _authService;

        public PresupuestosController(IPresupuestoRepository presRepo, IProductoRepository prodRepo, IAuthenticationService authService)
        {
            presupuestoRepository = presRepo;
            productoRepository = prodRepo;
            _authService = authService;
        }

        public IActionResult Index()
        {
            // Seguridad: ¿Está logueado?
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            
            // Seguridad: ¿Es Admin O Cliente? (Cualquiera de los dos pasa)
            if (!_authService.HasAccessLevel("Administrador") && !_authService.HasAccessLevel("Cliente")) 
            {
                return RedirectToAction("AccesoDenegado", "Login");
            }

            var lista = presupuestoRepository.ListarPresupuestos();
            return View(lista);
        }

        public IActionResult Details(int id)
        {
            // Seguridad: Admin O Cliente
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            if (!_authService.HasAccessLevel("Administrador") && !_authService.HasAccessLevel("Cliente")) 
            {
                return RedirectToAction("AccesoDenegado", "Login");
            }

            var presupuesto = presupuestoRepository.ObtenerPresupuestoID(id);
            
            if (presupuesto == null) return NotFound();

            return View(presupuesto);
        }

            // ---------------------------------------------------------
        // ACCIONES DE CREACIÓN (CREATE)
        // ---------------------------------------------------------

        // GET: Muestra el formulario para crear el presupuesto (Solo encabezado)
        public IActionResult Create()
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction("AccesoDenegado", "Login");

            return View();
        }


        [HttpPost]
        public IActionResult Create(PresupuestoViewModel presupuestoVM)
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction("AccesoDenegado", "Login");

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
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction("AccesoDenegado", "Login");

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
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction("AccesoDenegado", "Login");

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
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction("AccesoDenegado", "Login");

            var presupuesto = presupuestoRepository.ObtenerPresupuestoID(id);
            if (presupuesto == null) return NotFound();
            return View(presupuesto);
        }

        // POST: Borrar de verdad
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction("AccesoDenegado", "Login");

            presupuestoRepository.EliminarPresupuestoPorID(id);
            return RedirectToAction(nameof(Index));
        }
        // ---------------------------------------------------------
        // ETAPA 3: AGREGAR PRODUCTO (CON VALIDACIÓN)
        // ---------------------------------------------------------

        // GET: Muestra el formulario para agregar producto
        [HttpGet]
        public IActionResult AgregarProducto(int id)
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction("AccesoDenegado", "Login");

            // 1. Buscamos los productos para llenar el Dropdown
            var productos = productoRepository.GetAllProductos();

            // 2. Preparamos el ViewModel
            var model = new AgregarProductoViewModel()
            {
                IdPresupuesto = id, // Pasamos el ID del presupuesto
                // Llenamos la lista desplegable (Value = IdProducto, Text = Descripcion)
                ListaProductos = new SelectList(productos, "IdProducto", "Descripcion")
            };

            return View(model);
        }

        // POST: Recibe los datos y valida
        [HttpPost]
        public IActionResult AgregarProducto(AgregarProductoViewModel model)
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction("AccesoDenegado", "Login");
            
            // 1. Validación de seguridad (Cantidad > 0, Producto seleccionado, etc.)
            if (!ModelState.IsValid)
            {
                // ¡IMPORTANTE! Si falla, la lista de productos se borra.
                // Hay que volver a cargarla antes de devolver la vista.
                var productos = productoRepository.GetAllProductos();
                model.ListaProductos = new SelectList(productos, "IdProducto", "Descripcion");
                
                return View(model); // Mostramos el error en pantalla
            }

            // 2. Si todo está bien, guardamos
            presupuestoRepository.AgregarProdyCantidadID(model.IdPresupuesto, model.IdProducto, model.Cantidad);

            // 3. Volvemos al detalle del presupuesto
            return RedirectToAction("Details", new { id = model.IdPresupuesto });
        }
    }
}