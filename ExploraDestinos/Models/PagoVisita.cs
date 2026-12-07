
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExploraDestinos.Models
{
    public class PagoVisita
    {
        public int Id { get; set; }

        [Required]
        public int SolicitudVisitaId { get; set; }

        public SolicitudVisita? SolicitudVisita { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Range(typeof(decimal), "0.01", "99999999")]
        public decimal Monto { get; set; }

        [Required(ErrorMessage = "Selecciona un método de pago")]
        [StringLength(50)]
        public string MetodoPago { get; set; } = string.Empty;

        [StringLength(255)]
        public string? ComprobanteUrl { get; set; }

        [StringLength(30)]
        public string Estado { get; set; } = "Pendiente";

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public DateTime? FechaRevision { get; set; }

        [StringLength(500)]
        public string? Observaciones { get; set; }
    }
}
