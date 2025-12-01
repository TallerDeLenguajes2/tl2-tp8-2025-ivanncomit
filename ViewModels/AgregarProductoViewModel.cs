using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering; // Necesario para SelectList

namespace TPTDL2.ViewModels
{
    public class AgregarProductoViewModel
    {
        // El ID del presupuesto al que le vamos a cargar cosas
        public int IdPresupuesto { get; set; }

        // El ID del producto que seleccionaste en el menú desplegable
        [Display(Name = "Producto a agregar")]
        [Required(ErrorMessage = "Debe seleccionar un producto.")]
        public int IdProducto { get; set; } // [cite: 115]

        // La cantidad a comprar
        [Display(Name = "Cantidad")]
        [Required(ErrorMessage = "La cantidad es obligatoria.")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a cero.")]
        public int Cantidad { get; set; } // [cite: 119]

        // Esta lista servirá para llenar el Dropdown (Select) en la vista
        public SelectList ListaProductos { get; set; } // [cite: 120]
    }
}