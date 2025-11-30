using Microsoft.AspNetCore.Mvc;
using TPTDL2.Models; 
using TPTDL2.Repositorys;

// Agregamos un namespace para organizar mejor el código (opcional pero recomendado)
namespace TPTDL2.Controllers 
{
    public class ProductosController : Controller
    {
        private ProductoRepository productoRepository;

        public ProductosController()
        {
            productoRepository = new ProductoRepository();
        }

        public IActionResult Index()
        {
            // CORRECCIÓN: El método en tu repositorio se llama GetAllProductos
            var productos = productoRepository.GetAllProductos(); 
            
            return View(productos); 
        }
        // GET: Muestra el formulario vacío
        public IActionResult Create()
        {
            return View();
        }

        // POST: Recibe los datos del formulario y guarda
        [HttpPost]
        public IActionResult Create(Producto producto)
        {
            if (ModelState.IsValid)
            {
                productoRepository.Alta(producto);
                return RedirectToAction(nameof(Index));
            }
            return View(producto);
        }

        // ---------------------------------------------------------
        // ACCIONES DE EDICIÓN (EDIT)
        // ---------------------------------------------------------

        // GET: Busca el producto y lo muestra en el formulario para editar
        public IActionResult Edit(int id)
        {
            var producto = productoRepository.DetallesProducto(id);
            if (producto == null)
            {
                return NotFound();
            }
            return View(producto);
        }

        // POST: Recibe los datos modificados y actualiza
        [HttpPost]
        public IActionResult Edit(int id, Producto producto)
        {
            if (id != producto.IdProducto)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                productoRepository.ModificarProd(id, producto);
                return RedirectToAction(nameof(Index));
            }
            return View(producto);
        }

        // ---------------------------------------------------------
        // ACCIONES DE BORRADO (DELETE)
        // ---------------------------------------------------------

        // GET: Muestra la pantalla de confirmación "¿Seguro desea borrar?"
        public IActionResult Delete(int id)
        {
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
            productoRepository.EliminarProductoPorID(id);
            return RedirectToAction(nameof(Index));
        }
    }
}