
using ExploraDestinos.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ExploraDestinos.Data
{
    public class ApplicationDbContext : IdentityDbContext<Usuario>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Pais> Paises { get; set; } = null!;

        public DbSet<Categoria> Categorias { get; set; } = null!;

        public DbSet<Destino> Destinos { get; set; } = null!;

        public DbSet<SolicitudVisita> SolicitudesVisita { get; set; } = null!;

        public DbSet<ConfiguracionAgencia> ConfiguracionesAgencia { get; set; } = null!;

        public DbSet<PagoVisita> PagosVisita { get; set; } = null!;
    }
}
