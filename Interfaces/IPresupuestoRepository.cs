using TPTDL2.Models;

namespace TPTDL2.Interfaces
{
    public interface IPresupuestoRepository
    {
        void CrearPresupuesto(Presupuesto presupuesto);
        List<Presupuesto> ListarPresupuestos();
        Presupuesto ObtenerPresupuestoID(int id);
        void AgregarProdyCantidadID(int idPresupuesto, int idProducto, int cantidad);
        bool EliminarPresupuestoPorID(int id);
        void ModificarPresupuesto(int id, string nuevoDestinatario);
    }
}