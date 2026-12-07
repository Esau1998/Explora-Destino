
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExploraDestinos.Models
{
    public class Destino
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del destino es obligatorio")]
        [StringLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La ciudad es obligatoria")]
        [StringLength(100)]
        public string Ciudad { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [StringLength(2000)]
        public string Descripcion { get; set; } = string.Empty;

        [StringLength(255)]
        public string? ImagenUrl { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? PrecioReferencial { get; set; }

        public int PaisId { get; set; }
        public Pais? Pais { get; set; }

        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }

        public bool Activo { get; set; } = true;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}
