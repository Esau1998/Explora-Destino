
using ExploraDestinos.Data;
using ExploraDestinos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace ExploraDestinos.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Página principal de Explora Destinos
        public async Task<IActionResult> Index()
        {
            var configuracion = await _context.ConfiguracionesAgencia
                .AsNoTracking()
                .FirstOrDefaultAsync();

            ViewBag.ConfiguracionAgencia = configuracion;

            return View();
        }

        // Catálogo independiente de destinos
        public async Task<IActionResult> Explorar()
        {
            // Obtener las categorías activas
            ViewBag.Categorias = await _context.Categorias
                .AsNoTracking()
                .Where(c => c.Activo)
                .OrderBy(c => c.Nombre)
                .ToListAsync();

            // Obtener los destinos activos
            var destinos = await _context.Destinos
                .Include(d => d.Pais)
                .Include(d => d.Categoria)
                .AsNoTracking()
                .Where(d => d.Activo)
                .OrderBy(d => d.Nombre)
                .ToListAsync();

            return View(destinos);
        }

        // Mostrar los detalles de un destino
        public async Task<IActionResult> Detalle(int? id)
        {
            if (id == null)
                return NotFound();

            var destino = await _context.Destinos
                .Include(d => d.Pais)
                .Include(d => d.Categoria)
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id && d.Activo);

            if (destino == null)
                return NotFound();

            return View(destino);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}
