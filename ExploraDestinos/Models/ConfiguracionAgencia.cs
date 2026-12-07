
using System.ComponentModel.DataAnnotations;

namespace ExploraDestinos.Models
{
    public class ConfiguracionAgencia
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la agencia es obligatorio.")]
        [StringLength(150)]
        public string NombreAgencia { get; set; } = "ExploraDestinos";

        [StringLength(200)]
        public string? Eslogan { get; set; }

        [StringLength(1000)]
        public string? Descripcion { get; set; }

        [StringLength(255)]
        public string? LogoUrl { get; set; }

        [StringLength(250)]
        public string? Direccion { get; set; }

        [StringLength(30)]
        public string? Telefono { get; set; }

        [StringLength(30)]
        public string? WhatsApp { get; set; }

        [EmailAddress(ErrorMessage = "Ingresa un correo válido.")]
        [StringLength(150)]
        public string? Correo { get; set; }

        [Url(ErrorMessage = "Ingresa una dirección web válida.")]
        [StringLength(300)]
        public string? SitioWeb { get; set; }

        [Url(ErrorMessage = "Ingresa un enlace válido.")]
        [StringLength(300)]
        public string? FacebookUrl { get; set; }

        [Url(ErrorMessage = "Ingresa un enlace válido.")]
        [StringLength(300)]
        public string? InstagramUrl { get; set; }

        [Url(ErrorMessage = "Ingresa un enlace válido.")]
        [StringLength(300)]
        public string? TikTokUrl { get; set; }

        [StringLength(200)]
        public string? HorarioAtencion { get; set; }

        [Url(ErrorMessage = "Ingresa un enlace de mapa válido.")]
        [StringLength(500)]
        public string? MapaUrl { get; set; }

        public DateTime FechaActualizacion { get; set; } = DateTime.Now;
    }
}
