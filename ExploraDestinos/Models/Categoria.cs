
using System.ComponentModel.DataAnnotations;

namespace ExploraDestinos.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la categoría es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Descripcion { get; set; }

        [StringLength(100)]
        public string? Icono { get; set; }

        public bool Activo { get; set; } = true;
    }
}
