using System.ComponentModel.DataAnnotations;
using System;

namespace TPTDL2.ViewModels
{
    public class PresupuestoViewModel
    {
        public int IdPresupuesto { get; set; }

        // Validación: Obligatorio
        [Display(Name = "Nombre del Destinatario")]
        [Required(ErrorMessage = "El nombre del destinatario es obligatorio.")]
        public string NombreDestinatario { get; set; } // [cite: 89, 91]

        // Validación: Fecha obligatoria
        [Display(Name = "Fecha de Creación")]
        [Required(ErrorMessage = "La fecha es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaCreacion { get; set; } // [cite: 96, 98]
    }
}