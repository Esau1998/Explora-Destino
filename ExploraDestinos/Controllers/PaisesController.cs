
using ExploraDestinos.Data;
using ExploraDestinos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExploraDestinos.Controllers
{
    public class PaisesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaisesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Mostrar países registrados
        public async Task<IActionResult> Index()
        {
            var paises = await _context.Paises
                .AsNoTracking()
                .OrderBy(p => p.Nombre)
                .ToListAsync();

            return View(paises);
        }

        // Mostrar formulario para registrar un país
        public IActionResult Crear()
        {
            return View();
        }

        // Guardar un país
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Pais pais)
        {
            if (ModelState.IsValid)
            {
                pais.FechaRegistro = DateTime.Now;
                pais.Activo = true;

                _context.Paises.Add(pais);
                await _context.SaveChangesAsync();

                TempData["Mensaje"] = "País registrado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            return View(pais);
        }

        // Mostrar formulario para editar
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null)
                return NotFound();

            var pais = await _context.Paises.FindAsync(id);

            if (pais == null)
                return NotFound();

            return View(pais);
        }

        // Guardar cambios del país
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Pais pais)
        {
            if (id != pais.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                var existente = await _context.Paises.FindAsync(id);

                if (existente == null)
                    return NotFound();

                existente.Nombre = pais.Nombre;
                existente.Continente = pais.Continente;
                existente.Capital = pais.Capital;
                existente.IdiomaOficial = pais.IdiomaOficial;
                existente.Moneda = pais.Moneda;
                existente.Descripcion = pais.Descripcion;
                existente.Cultura = pais.Cultura;
                existente.Gastronomia = pais.Gastronomia;
                existente.Tradiciones = pais.Tradiciones;
                existente.Costumbres = pais.Costumbres;
                existente.Patrimonio = pais.Patrimonio;
                existente.Festividades = pais.Festividades;
                existente.ImagenUrl = pais.ImagenUrl;
                existente.Activo = pais.Activo;

                await _context.SaveChangesAsync();

                TempData["Mensaje"] = "País actualizado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            return View(pais);
        }

        // Mostrar confirmación para desactivar
        public async Task<IActionResult> Eliminar(int? id)
        {
            if (id == null)
                return NotFound();

            var pais = await _context.Paises
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pais == null)
                return NotFound();

            return View(pais);
        }

        // Desactivar país sin borrar sus registros
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            var pais = await _context.Paises.FindAsync(id);

            if (pais == null)
            {
                TempData["Mensaje"] = "No se encontró el país.";
            }
            else
            {
                pais.Activo = false;

                await _context.SaveChangesAsync();

                TempData["Mensaje"] = "País desactivado correctamente.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
