using TPTDL2.Models;

namespace TPTDL2.Interfaces // O el namespace que uses
{
    public interface IProductoRepository
    {
        void Alta(Producto producto);
        void ModificarProd(int id, Producto producto);
        List<Producto> GetAllProductos();
        Producto DetallesProducto(int id);
        bool EliminarProductoPorID(int id);
    }
}