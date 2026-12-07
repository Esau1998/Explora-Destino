
using ExploraDestinos.Data;
using ExploraDestinos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ExploraDestinos.Controllers
{
    public class DestinosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DestinosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Mostrar todos los destinos
        public async Task<IActionResult> Index()
        {
            var destinos = await _context.Destinos
                .Include(d => d.Pais)
                .Include(d => d.Categoria)
                .AsNoTracking()
                .OrderBy(d => d.Nombre)
                .ToListAsync();

            return View(destinos);
        }

        // Mostrar formulario de registro
        public async Task<IActionResult> Crear()
        {
            await CargarListas();
            return View();
        }

        // Guardar destino
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Destino destino)
        {
            if (!await _context.Paises.AnyAsync(p =>
                p.Id == destino.PaisId && p.Activo) ||
                !await _context.Categorias.AnyAsync(c =>
                c.Id == destino.CategoriaId && c.Activo))
            {
                ModelState.AddModelError("", "Selecciona un país y una categoría válidos.");
            }

            if (ModelState.IsValid)
            {
                destino.FechaRegistro = DateTime.Now;
                destino.Activo = true;

                _context.Destinos.Add(destino);
                await _context.SaveChangesAsync();

                TempData["Mensaje"] = "Destino registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            await CargarListas(destino.PaisId, destino.CategoriaId);
            return View(destino);
        }

        // Mostrar formulario de edición
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null)
                return NotFound();

            var destino = await _context.Destinos.FindAsync(id);

            if (destino == null)
                return NotFound();

            await CargarListas(destino.PaisId, destino.CategoriaId);
            return View(destino);
        }

        // Guardar cambios
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Destino destino)
        {
            if (id != destino.Id)
                return NotFound();

            if (!await _context.Paises.AnyAsync(p =>
                p.Id == destino.PaisId && p.Activo) ||
                !await _context.Categorias.AnyAsync(c =>
                c.Id == destino.CategoriaId && c.Activo))
            {
                ModelState.AddModelError("", "Selecciona un país y una categoría válidos.");
            }

            if (ModelState.IsValid)
            {
                var existente = await _context.Destinos.FindAsync(id);

                if (existente == null)
                    return NotFound();

                existente.Nombre = destino.Nombre;
                existente.Ciudad = destino.Ciudad;
                existente.Descripcion = destino.Descripcion;
                existente.ImagenUrl = destino.ImagenUrl;
                existente.PrecioReferencial = destino.PrecioReferencial;
                existente.PaisId = destino.PaisId;
                existente.CategoriaId = destino.CategoriaId;
                existente.Activo = destino.Activo;

                await _context.SaveChangesAsync();

                TempData["Mensaje"] = "Destino actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            await CargarListas(destino.PaisId, destino.CategoriaId);
            return View(destino);
        }

        // Confirmar eliminación
        public async Task<IActionResult> Eliminar(int? id)
        {
            if (id == null)
                return NotFound();

            var destino = await _context.Destinos
                .Include(d => d.Pais)
                .Include(d => d.Categoria)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (destino == null)
                return NotFound();

            return View(destino);
        }

        // Ejecutar eliminación
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            var destino = await _context.Destinos.FindAsync(id);

            if (destino != null)
            {
                destino.Activo = false;

                await _context.SaveChangesAsync();

                TempData["Mensaje"] = "Destino desactivado correctamente.";
            }
            else
            {
                TempData["Mensaje"] = "No se encontró el destino.";
            }

            return RedirectToAction(nameof(Index));
        }


        private async Task CargarListas(int? paisId = null, int? categoriaId = null)
        {
            var paises = await _context.Paises
                .Where(p => p.Activo)
                .OrderBy(p => p.Nombre)
                .ToListAsync();

            var categorias = await _context.Categorias
                .Where(c => c.Activo)
                .OrderBy(c => c.Nombre)
                .ToListAsync();

            ViewBag.Paises = new SelectList(paises, "Id", "Nombre", paisId);
            ViewBag.Categorias = new SelectList(categorias, "Id", "Nombre", categoriaId);
        }
    }
}
