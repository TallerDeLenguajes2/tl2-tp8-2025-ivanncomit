using Microsoft.AspNetCore.Mvc;
using TPTDL2.Models; 
using TPTDL2.Repositorys;

public class ProductosController : Controller
{
    private ProductoRepository productoRepository;

    public ProductosController()
    {
        productoRepository = new ProductoRepository();
    }

    public IActionResult Index()
    {

        var productos = productoRepository.ListarProductos(); 
        
        return View(productos); 
    }
}