
using System.ComponentModel.DataAnnotations;

namespace ExploraDestinos.Models
{
    public class Pais
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del país es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Continente { get; set; }

        [StringLength(100)]
        public string? Capital { get; set; }

        [StringLength(150)]
        public string? IdiomaOficial { get; set; }

        [StringLength(100)]
        public string? Moneda { get; set; }

        [StringLength(2000)]
        public string? Descripcion { get; set; }

        [StringLength(2000)]
        public string? Cultura { get; set; }

        [StringLength(2000)]
        public string? Gastronomia { get; set; }

        [StringLength(2000)]
        public string? Tradiciones { get; set; }

        [StringLength(2000)]
        public string? Costumbres { get; set; }

        [StringLength(2000)]
        public string? Patrimonio { get; set; }

        [StringLength(2000)]
        public string? Festividades { get; set; }

        [StringLength(500)]
        public string? ImagenUrl { get; set; }

        public bool Activo { get; set; } = true;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}
