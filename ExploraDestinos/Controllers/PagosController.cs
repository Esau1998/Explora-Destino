
using ExploraDestinos.Data;
using ExploraDestinos.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExploraDestinos.Controllers
{
    [Authorize]
    public class PagosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Usuario> _userManager;
        private readonly IWebHostEnvironment _environment;

        public PagosController(
            ApplicationDbContext context,
            UserManager<Usuario> userManager,
            IWebHostEnvironment environment)
        {
            _context = context;
            _userManager = userManager;
            _environment = environment;
        }

        // VISITANTE: mostrar formulario de pago
        [Authorize(Roles = "Visitante")]
        [HttpGet]
        public async Task<IActionResult> Registrar(int solicitudId)
        {
            var usuarioId = _userManager.GetUserId(User);

            var solicitud = await _context.SolicitudesVisita
                .Include(s => s.Destino)
                .FirstOrDefaultAsync(s =>
                    s.Id == solicitudId &&
                    s.UsuarioId == usuarioId);

            if (solicitud == null)
                return NotFound();

            if (solicitud.Estado != "Aprobada")
            {
                TempData["Error"] =
                    "Solo puedes pagar solicitudes aprobadas.";

                return RedirectToAction(
                    "MisSolicitudes",
                    "SolicitudesVisita");
            }

            if (solicitud.Destino?.PrecioReferencial == null ||
                solicitud.Destino.PrecioReferencial <= 0)
            {
                TempData["Error"] =
                    "Este destino todavía no tiene un precio configurado.";

                return RedirectToAction(
                    "MisSolicitudes",
                    "SolicitudesVisita");
            }

            bool pagoExistente = await _context.PagosVisita
                .AnyAsync(p =>
                    p.SolicitudVisitaId == solicitudId &&
                    p.Estado != "Rechazado");

            if (pagoExistente)
            {
                TempData["Error"] =
                    "Esta solicitud ya tiene un pago registrado.";

                return RedirectToAction(nameof(MisPagos));
            }

            ViewBag.Solicitud = solicitud;

            ViewBag.Monto =
                solicitud.Destino.PrecioReferencial.Value *
                solicitud.CantidadPersonas;

            return View();
        }

        // VISITANTE: registrar pago y comprobante
        [Authorize(Roles = "Visitante")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(
            int solicitudId,
            string metodoPago,
            IFormFile comprobante)
        {
            var usuarioId = _userManager.GetUserId(User);

            var solicitud = await _context.SolicitudesVisita
                .Include(s => s.Destino)
                .FirstOrDefaultAsync(s =>
                    s.Id == solicitudId &&
                    s.UsuarioId == usuarioId);

            if (solicitud == null)
                return NotFound();

            if (solicitud.Estado != "Aprobada")
            {
                TempData["Error"] =
                    "Solo puedes pagar solicitudes aprobadas.";

                return RedirectToAction(
                    "MisSolicitudes",
                    "SolicitudesVisita");
            }

            if (solicitud.Destino?.PrecioReferencial == null ||
                solicitud.Destino.PrecioReferencial <= 0)
            {
                TempData["Error"] =
                    "El destino no tiene un precio válido.";

                return RedirectToAction(
                    "MisSolicitudes",
                    "SolicitudesVisita");
            }

            bool pagoExistente = await _context.PagosVisita
                .AnyAsync(p =>
                    p.SolicitudVisitaId == solicitudId &&
                    p.Estado != "Rechazado");

            if (pagoExistente)
            {
                TempData["Error"] =
                    "Esta solicitud ya tiene un pago registrado.";

                return RedirectToAction(nameof(MisPagos));
            }

            string[] metodosPermitidos =
            {
                "Transferencia de demostración",
                "Efectivo de demostración",
                "Tarjeta de demostración"
            };

            if (!metodosPermitidos.Contains(metodoPago))
            {
                TempData["Error"] =
                    "Selecciona un método de pago válido.";

                return RedirectToAction(
                    nameof(Registrar),
                    new { solicitudId });
            }

            if (comprobante == null || comprobante.Length == 0)
            {
                TempData["Error"] =
                    "Debes adjuntar el comprobante.";

                return RedirectToAction(
                    nameof(Registrar),
                    new { solicitudId });
            }

            const long limiteArchivo = 5 * 1024 * 1024;

            if (comprobante.Length > limiteArchivo)
            {
                TempData["Error"] =
                    "El comprobante no puede superar los 5 MB.";

                return RedirectToAction(
                    nameof(Registrar),
                    new { solicitudId });
            }

            string extension = Path.GetExtension(
                comprobante.FileName).ToLowerInvariant();

            if (extension != ".jpg" &&
                extension != ".jpeg" &&
                extension != ".png" &&
                extension != ".webp")
            {
                TempData["Error"] =
                    "Solo se permiten imágenes JPG, PNG o WEBP.";

                return RedirectToAction(
                    nameof(Registrar),
                    new { solicitudId });
            }

            if (!await EsImagenValida(comprobante, extension))
            {
                TempData["Error"] =
                    "El archivo seleccionado no es una imagen válida.";

                return RedirectToAction(
                    nameof(Registrar),
                    new { solicitudId });
            }

            decimal monto =
                solicitud.Destino.PrecioReferencial.Value *
                solicitud.CantidadPersonas;

            string carpeta = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "comprobantes");

            Directory.CreateDirectory(carpeta);

            string nombreArchivo =
                Guid.NewGuid().ToString("N") + extension;

            string rutaArchivo = Path.Combine(
                carpeta,
                nombreArchivo);

            using (var stream = new FileStream(
                rutaArchivo,
                FileMode.Create))
            {
                await comprobante.CopyToAsync(stream);
            }

            var pago = new PagoVisita
            {
                SolicitudVisitaId = solicitud.Id,
                Monto = monto,
                MetodoPago = metodoPago,
                ComprobanteUrl =
                    "/uploads/comprobantes/" + nombreArchivo,
                Estado = "Pendiente",
                FechaRegistro = DateTime.Now
            };

            _context.PagosVisita.Add(pago);

            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Tu pago fue registrado correctamente. Ya puedes consultar tu ticket.";

            return RedirectToAction(nameof(MisPagos));
        }

        // VISITANTE: consultar sus pagos
        [Authorize(Roles = "Visitante")]
        public async Task<IActionResult> MisPagos()
        {
            var usuarioId = _userManager.GetUserId(User);

            var pagos = await _context.PagosVisita
                .Include(p => p.SolicitudVisita)
                .ThenInclude(s => s!.Destino)
                .Where(p =>
                    p.SolicitudVisita!.UsuarioId == usuarioId)
                .OrderByDescending(p => p.FechaRegistro)
                .ToListAsync();

            return View(pagos);
        }

        // VISITANTE: consultar e imprimir su ticket
        [Authorize(Roles = "Visitante")]
        [HttpGet]
        public async Task<IActionResult> Ticket(int id)
        {
            var usuarioId = _userManager.GetUserId(User);

            var pago = await _context.PagosVisita
                .Include(p => p.SolicitudVisita)
                .ThenInclude(s => s!.Destino)
                .FirstOrDefaultAsync(p =>
                    p.Id == id &&
                    p.SolicitudVisita!.UsuarioId == usuarioId);

            if (pago == null)
                return NotFound();

            return View(pago);
        }

        // ADMINISTRADOR: consultar todos los pagos
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Index()
        {
            var pagos = await _context.PagosVisita
                .Include(p => p.SolicitudVisita)
                .ThenInclude(s => s!.Usuario)
                .Include(p => p.SolicitudVisita)
                .ThenInclude(s => s!.Destino)
                .OrderByDescending(p => p.FechaRegistro)
                .ToListAsync();

            return View(pagos);
        }

        // ADMINISTRADOR: aprobar pago
        [Authorize(Roles = "Administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Aprobar(int id)
        {
            var pago = await _context.PagosVisita
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pago == null)
                return NotFound();

            if (pago.Estado != "Pendiente")
            {
                TempData["Error"] =
                    "Este pago ya fue revisado.";

                return RedirectToAction(nameof(Index));
            }

            pago.Estado = "Aprobado";
            pago.FechaRevision = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "El pago fue aprobado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        // ADMINISTRADOR: rechazar pago
        [Authorize(Roles = "Administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rechazar(int id)
        {
            var pago = await _context.PagosVisita
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pago == null)
                return NotFound();

            if (pago.Estado != "Pendiente")
            {
                TempData["Error"] =
                    "Este pago ya fue revisado.";

                return RedirectToAction(nameof(Index));
            }

            pago.Estado = "Rechazado";
            pago.FechaRevision = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "El pago fue rechazado.";

            return RedirectToAction(nameof(Index));
        }

        // VALIDAR QUE EL ARCHIVO SEA UNA IMAGEN REAL
        private async Task<bool> EsImagenValida(
            IFormFile archivo,
            string extension)
        {
            byte[] firma = new byte[12];

            using var stream = archivo.OpenReadStream();

            int leidos = await stream.ReadAsync(
                firma.AsMemory(0, firma.Length));

            if (extension == ".jpg" || extension == ".jpeg")
            {
                return leidos >= 3 &&
                    firma[0] == 0xFF &&
                    firma[1] == 0xD8 &&
                    firma[2] == 0xFF;
            }

            if (extension == ".png")
            {
                return leidos >= 8 &&
                    firma[0] == 0x89 &&
                    firma[1] == 0x50 &&
                    firma[2] == 0x4E &&
                    firma[3] == 0x47 &&
                    firma[4] == 0x0D &&
                    firma[5] == 0x0A &&
                    firma[6] == 0x1A &&
                    firma[7] == 0x0A;
            }

            if (extension == ".webp")
            {
                return leidos >= 12 &&
                    firma[0] == 'R' &&
                    firma[1] == 'I' &&
                    firma[2] == 'F' &&
                    firma[3] == 'F' &&
                    firma[8] == 'W' &&
                    firma[9] == 'E' &&
                    firma[10] == 'B' &&
                    firma[11] == 'P';
            }

            return false;
        }
    }
}
