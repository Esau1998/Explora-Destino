
using ExploraDestinos.Data;
using ExploraDestinos.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExploraDestinos.Controllers
{
    [Authorize]
    public class SolicitudesVisitaController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Usuario> _userManager;

        public SolicitudesVisitaController(
            ApplicationDbContext context,
            UserManager<Usuario> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // VISITANTE: consultar sus solicitudes
        [Authorize(Roles = "Visitante")]
        public async Task<IActionResult> MisSolicitudes()
        {
            var usuarioId = _userManager.GetUserId(User);

            var solicitudes = await _context.SolicitudesVisita
                .Include(s => s.Destino)
                .ThenInclude(d => d!.Pais)
                .Where(s => s.UsuarioId == usuarioId)
                .OrderByDescending(s => s.FechaSolicitud)
                .ToListAsync();

            return View(solicitudes);
        }

        // VISITANTE: mostrar formulario de creación
        [Authorize(Roles = "Visitante")]
        [HttpGet]
        public async Task<IActionResult> Crear(int destinoId)
        {
            var destino = await _context.Destinos
                .FirstOrDefaultAsync(d => d.Id == destinoId && d.Activo);

            if (destino == null)
                return NotFound();

            var usuario = await _userManager.GetUserAsync(User);

            var solicitud = new SolicitudVisita
            {
                DestinoId = destinoId,
                NombreVisitante = usuario?.NombreCompleto ?? "",
                Correo = usuario?.Email ?? "",
                Telefono = usuario?.PhoneNumber ?? "",
                FechaVisita = DateTime.Now.AddDays(1),
                CantidadPersonas = 1
            };

            ViewBag.Destino = destino;

            return View(solicitud);
        }

        // VISITANTE: guardar solicitud
        [Authorize(Roles = "Visitante")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(SolicitudVisita solicitud)
        {
            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null)
                return Challenge();

            var destino = await _context.Destinos
                .FirstOrDefaultAsync(d =>
                    d.Id == solicitud.DestinoId && d.Activo);

            if (destino == null)
                return NotFound();

            if (!solicitud.FechaVisita.HasValue ||
                solicitud.FechaVisita.Value <= DateTime.Now)
            {
                ModelState.AddModelError(
                    "FechaVisita",
                    "Selecciona una fecha y hora futura.");
            }

            if (solicitud.CantidadPersonas < 1 ||
                solicitud.CantidadPersonas > 50)
            {
                ModelState.AddModelError(
                    "CantidadPersonas",
                    "La cantidad debe estar entre 1 y 50 personas.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Destino = destino;
                return View(solicitud);
            }

            solicitud.Id = 0;
            solicitud.UsuarioId = usuario.Id;
            solicitud.Usuario = null;
            solicitud.FechaSolicitud = DateTime.Now;
            solicitud.Estado = "Pendiente";

            _context.SolicitudesVisita.Add(solicitud);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Tu solicitud fue registrada correctamente.";

            return RedirectToAction(nameof(MisSolicitudes));
        }

        // VISITANTE: mostrar formulario de edición
        [Authorize(Roles = "Visitante")]
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var usuarioId = _userManager.GetUserId(User);

            var solicitud = await _context.SolicitudesVisita
                .Include(s => s.Destino)
                .FirstOrDefaultAsync(s =>
                    s.Id == id && s.UsuarioId == usuarioId);

            if (solicitud == null)
                return NotFound();

            if (solicitud.Estado != "Pendiente")
            {
                TempData["Error"] =
                    "Solo puedes editar solicitudes pendientes.";

                return RedirectToAction(nameof(MisSolicitudes));
            }

            return View(solicitud);
        }

        // VISITANTE: guardar cambios de edición
        [Authorize(Roles = "Visitante")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(
            int id,
            DateTime? FechaVisita,
            int CantidadPersonas,
            string? Mensaje)
        {
            var usuarioId = _userManager.GetUserId(User);

            var solicitud = await _context.SolicitudesVisita
                .FirstOrDefaultAsync(s =>
                    s.Id == id && s.UsuarioId == usuarioId);

            if (solicitud == null)
                return NotFound();

            if (solicitud.Estado != "Pendiente")
            {
                TempData["Error"] =
                    "Solo puedes editar solicitudes pendientes.";

                return RedirectToAction(nameof(MisSolicitudes));
            }

            if (!FechaVisita.HasValue ||
                FechaVisita.Value <= DateTime.Now)
            {
                ModelState.AddModelError(
                    "FechaVisita",
                    "Selecciona una fecha y hora futura.");
            }

            if (CantidadPersonas < 1 || CantidadPersonas > 50)
            {
                ModelState.AddModelError(
                    "CantidadPersonas",
                    "La cantidad debe estar entre 1 y 50 personas.");
            }

            if (Mensaje?.Length > 1000)
            {
                ModelState.AddModelError(
                    "Mensaje",
                    "El mensaje no puede superar los 1000 caracteres.");
            }

            if (!ModelState.IsValid)
            {
                solicitud.FechaVisita = FechaVisita;
                solicitud.CantidadPersonas = CantidadPersonas;
                solicitud.Mensaje = Mensaje;
                solicitud.Destino = await _context.Destinos
                    .FirstOrDefaultAsync(d => d.Id == solicitud.DestinoId);

                return View(solicitud);
            }

            solicitud.FechaVisita = FechaVisita;
            solicitud.CantidadPersonas = CantidadPersonas;
            solicitud.Mensaje = Mensaje;

            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Tu solicitud fue actualizada correctamente.";

            return RedirectToAction(nameof(MisSolicitudes));
        }

        // VISITANTE: cancelar solicitud pendiente
        [Authorize(Roles = "Visitante")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancelar(int id)
        {
            var usuarioId = _userManager.GetUserId(User);

            var solicitud = await _context.SolicitudesVisita
                .FirstOrDefaultAsync(s =>
                    s.Id == id && s.UsuarioId == usuarioId);

            if (solicitud == null)
                return NotFound();

            if (solicitud.Estado != "Pendiente")
            {
                TempData["Error"] =
                    "Solo puedes cancelar solicitudes pendientes.";

                return RedirectToAction(nameof(MisSolicitudes));
            }

            solicitud.Estado = "Cancelada";

            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "La solicitud fue cancelada correctamente.";

            return RedirectToAction(nameof(MisSolicitudes));
        }

        // ADMINISTRADOR: consultar todas las solicitudes
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Index()
        {
            var solicitudes = await _context.SolicitudesVisita
                .Include(s => s.Usuario)
                .Include(s => s.Destino)
                .ThenInclude(d => d!.Pais)
                .OrderByDescending(s => s.FechaSolicitud)
                .ToListAsync();

            return View(solicitudes);
        }

        // ADMINISTRADOR: aprobar solicitud
        [Authorize(Roles = "Administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Aprobar(int id)
        {
            var solicitud = await _context.SolicitudesVisita
                .FirstOrDefaultAsync(s => s.Id == id);

            if (solicitud == null)
                return NotFound();

            if (solicitud.Estado != "Pendiente")
            {
                TempData["Error"] = "Esta solicitud ya no está pendiente.";
                return RedirectToAction(nameof(Index));
            }

            solicitud.Estado = "Aprobada";

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Solicitud aprobada correctamente.";

            return RedirectToAction(nameof(Index));
        }

        // ADMINISTRADOR: rechazar solicitud
        [Authorize(Roles = "Administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rechazar(int id)
        {
            var solicitud = await _context.SolicitudesVisita
                .FirstOrDefaultAsync(s => s.Id == id);

            if (solicitud == null)
                return NotFound();

            if (solicitud.Estado != "Pendiente")
            {
                TempData["Error"] = "Esta solicitud ya no está pendiente.";
                return RedirectToAction(nameof(Index));
            }

            solicitud.Estado = "Rechazada";

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Solicitud rechazada correctamente.";

            return RedirectToAction(nameof(Index));
        }
    }
}
