using Microsoft.AspNetCore.Mvc;
using TPTDL2.Models; 
using TPTDL2.Repositorys;
using TPTDL2.ViewModels;
using TPTDL2.Interfaces;

// Agregamos un namespace para organizar mejor el código (opcional pero recomendado)
namespace TPTDL2.Controllers 
{
    public class ProductosController : Controller
    {
        private readonly IProductoRepository productoRepository;
        private readonly IAuthenticationService _authService;

        public ProductosController(IProductoRepository repo, IAuthenticationService authService)
        {
            productoRepository = repo; // Ya no hacemos "new ...()"
            _authService = authService;
        }

        public IActionResult Index()
        {
            // 1. Si no está logueado -> Login
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");

            // 2. Si no es Admin -> Acceso Denegado
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction("AccesoDenegado", "Login");
            // CORRECCIÓN: El método en tu repositorio se llama GetAllProductos
            var productos = productoRepository.GetAllProductos(); 
            
            return View(productos); 
        }
        // GET: Muestra el formulario vacío
        public IActionResult Create()
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");

            // 2. Si no es Admin -> Acceso Denegado
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction("AccesoDenegado", "Login");
            return View();
        }

        // POST: Recibe los datos del formulario y valida
        [HttpPost]
        public IActionResult Create(ProductoViewModel productoVM) // Ahora recibimos el ViewModel
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");

            // 2. Si no es Admin -> Acceso Denegado
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction("AccesoDenegado", "Login");
            // 1. PREGUNTAMOS: ¿Cumple las reglas? (Required, Range, etc.)
            if (!ModelState.IsValid)
            {
                // Si falla, devolvemos el formulario con los errores para que el usuario corrija
                return View(productoVM);
            }

            // 2. SI ES VÁLIDO: Pasamos los datos del ViewModel al Modelo real (Mapeo)
            var nuevoProducto = new Producto()
            {
                Descripcion = productoVM.Descripcion,
                Precio = productoVM.Precio
            };

            // 3. Guardamos en base de datos
            productoRepository.Alta(nuevoProducto);
            return RedirectToAction(nameof(Index));
        }

        // ---------------------------------------------------------
        // ACCIONES DE EDICIÓN (EDIT)
        // ---------------------------------------------------------

        // GET: Busca el producto y lo convierte a ViewModel para mostrarlo
        public IActionResult Edit(int id)
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");

            // 2. Si no es Admin -> Acceso Denegado
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction("AccesoDenegado", "Login");

            var producto = productoRepository.DetallesProducto(id);
            if (producto == null)
            {
                return NotFound();
            }

            // Convertimos (Mapeamos) de Producto -> ProductoViewModel
            var viewModel = new ProductoViewModel
            {
                IdProducto = producto.IdProducto,
                Descripcion = producto.Descripcion,
                Precio = producto.Precio
            };

            return View(viewModel);
        }

        // POST: Recibe los datos modificados y valida
        [HttpPost]
        public IActionResult Edit(int id, ProductoViewModel productoVM)
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");

            // 2. Si no es Admin -> Acceso Denegado
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction("AccesoDenegado", "Login");

            if (id != productoVM.IdProducto) return NotFound();

            // 1. Validación de seguridad
            if (!ModelState.IsValid)
            {
                return View(productoVM);
            }

            // 2. Mapeo Manual (ViewModel -> Modelo)
            var productoAEditar = new Producto()
            {
                IdProducto = productoVM.IdProducto,
                Descripcion = productoVM.Descripcion,
                Precio = productoVM.Precio
            };

            // 3. Guardamos cambios
            productoRepository.ModificarProd(id, productoAEditar);
            return RedirectToAction(nameof(Index));
        }

        // ---------------------------------------------------------
        // ACCIONES DE BORRADO (DELETE)
        // ---------------------------------------------------------

        // GET: Muestra la pantalla de confirmación "¿Seguro desea borrar?"
        public IActionResult Delete(int id)
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");

            // 2. Si no es Admin -> Acceso Denegado
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction("AccesoDenegado", "Login");

            var producto = productoRepository.DetallesProducto(id);
            if (producto == null)
            {
                return NotFound();
            }
            return View(producto);
        }

        // POST: Ejecuta el borrado real
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");

            // 2. Si no es Admin -> Acceso Denegado
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction("AccesoDenegado", "Login");
            
            productoRepository.EliminarProductoPorID(id);
            return RedirectToAction(nameof(Index));
        }
    }
}