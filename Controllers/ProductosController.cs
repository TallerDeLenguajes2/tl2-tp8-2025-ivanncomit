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
    }
}