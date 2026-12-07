
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ExploraDestinos.Models
{
    public class Usuario : IdentityUser
    {
        public string NombreCompleto { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public bool Activo { get; set; } = true;

        [StringLength(255)]
        public string? FotoPerfilUrl { get; set; }

        [StringLength(255)]
        public string? FotoPortadaUrl { get; set; }
    }
}
