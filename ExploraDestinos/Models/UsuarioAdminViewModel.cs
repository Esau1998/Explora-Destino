
using System.ComponentModel.DataAnnotations;

namespace ExploraDestinos.Models
{
    public class UsuarioAdminViewModel
    {
        public string? Id { get; set; }

        [Required(ErrorMessage = "El nombre completo es obligatorio.")]
        [StringLength(150)]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingresa un correo electrónico válido.")]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debes seleccionar un rol.")]
        public string Rol { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;

        [DataType(DataType.Password)]
        public string? Contrasena { get; set; }
    }
}
