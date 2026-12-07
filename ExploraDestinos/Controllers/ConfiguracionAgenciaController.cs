
using ExploraDestinos.Data;
using ExploraDestinos.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExploraDestinos.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ConfiguracionAgenciaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ConfiguracionAgenciaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Mostrar la configuración de la agencia
        public async Task<IActionResult> Index()
        {
            var configuracion = await _context.ConfiguracionesAgencia
                .FirstOrDefaultAsync();

            if (configuracion == null)
            {
                configuracion = new ConfiguracionAgencia
                {
                    NombreAgencia = "ExploraDestinos",
                    Eslogan = "Descubre lugares, vive experiencias.",
                    FechaActualizacion = DateTime.Now
                };

                _context.ConfiguracionesAgencia.Add(configuracion);
                await _context.SaveChangesAsync();
            }

            return View(configuracion);
        }

        // Guardar los cambios de configuración
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ConfiguracionAgencia modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var configuracion = await _context.ConfiguracionesAgencia
                .FirstOrDefaultAsync();

            if (configuracion == null)
            {
                configuracion = new ConfiguracionAgencia();
                _context.ConfiguracionesAgencia.Add(configuracion);
            }

            configuracion.NombreAgencia = modelo.NombreAgencia;
            configuracion.Eslogan = modelo.Eslogan;
            configuracion.Descripcion = modelo.Descripcion;
            configuracion.LogoUrl = modelo.LogoUrl;
            configuracion.Direccion = modelo.Direccion;
            configuracion.Telefono = modelo.Telefono;
            configuracion.WhatsApp = modelo.WhatsApp;
            configuracion.Correo = modelo.Correo;
            configuracion.SitioWeb = modelo.SitioWeb;
            configuracion.FacebookUrl = modelo.FacebookUrl;
            configuracion.InstagramUrl = modelo.InstagramUrl;
            configuracion.TikTokUrl = modelo.TikTokUrl;
            configuracion.HorarioAtencion = modelo.HorarioAtencion;
            configuracion.MapaUrl = modelo.MapaUrl;
            configuracion.FechaActualizacion = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "La configuración de la agencia se guardó correctamente.";

            return RedirectToAction(nameof(Index));
        }
    }
}
