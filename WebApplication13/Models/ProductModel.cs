using System.ComponentModel.DataAnnotations;

namespace WebApplication13.Models
{
    public class ProductModel
    {
        // 1. Campo ID (Clave principal)
        public int Id { get; set; }

        // --- Los 4 Campos de Datos Requeridos ---

        // 2. Nombre
        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [Display(Name = "Nombre")]
        public string Name { get; set; }

        // 3. Descripción
        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [Display(Name = "Descripción")]
        public string Description { get; set; }

        // 4. Precio
        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Display(Name = "Precio")]
        [Range(0.01, 10000.00, ErrorMessage = "El precio debe ser un valor positivo.")]
        public decimal Price { get; set; }

        // 5. Categoría (El nuevo cuarto campo)
        [Required(ErrorMessage = "La categoría es obligatoria.")]
        [Display(Name = "Categoría")]
        public string Category { get; set; }
    }
}