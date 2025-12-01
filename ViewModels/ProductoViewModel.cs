using System.ComponentModel.DataAnnotations; // Necesario para las validaciones

namespace TPTDL2.ViewModels
{
    public class ProductoViewModel
    {
        // Se incluye Id para cuando tengamos que Editar
        public int IdProducto { get; set; }

        // Validación 1: Título bonito y longitud máxima
        [Display(Name = "Descripción del Producto")]
        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(250, ErrorMessage = "La descripción no puede superar los 250 caracteres.")] 
        public string Descripcion { get; set; } // [cite: 71]

        // Validación 2: Obligatorio y Mayor a 0
        [Display(Name = "Precio Unitario")]
        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0.")]
        public int Precio { get; set; } // [cite: 75]
    }
}