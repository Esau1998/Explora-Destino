
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExploraDestinos.Models
{
    public class SolicitudVisita
    {
        public int Id { get; set; }

        // Visitante que realiza la solicitud
        public string? UsuarioId { get; set; }

        public Usuario? Usuario { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(150)]
        public string NombreVisitante { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Ingresa un correo válido")]
        [StringLength(150)]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [StringLength(20)]
        public string Telefono { get; set; } = string.Empty;

        // Destino seleccionado
        public int DestinoId { get; set; }

        public Destino? Destino { get; set; }

        // Fecha y hora deseadas
        [Required(ErrorMessage = "Selecciona la fecha y hora de visita")]
        [DataType(DataType.DateTime)]
        public DateTime? FechaVisita { get; set; }

        // Cantidad de visitantes
        [Range(1, 50, ErrorMessage = "La cantidad debe estar entre 1 y 50 personas")]
        public int CantidadPersonas { get; set; } = 1;

        [StringLength(1000)]
        public string? Mensaje { get; set; }

        // Fecha de creación de la solicitud
        public DateTime FechaSolicitud { get; set; } = DateTime.Now;

        // Pendiente, Aprobada o Rechazada
        [StringLength(30)]
        public string Estado { get; set; } = "Pendiente";
    }
}
