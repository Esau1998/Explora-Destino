
using ExploraDestinos.Data;
using ExploraDestinos.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExploraDestinos.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class AdminController : Controller
    {
        private readonly UserManager<Usuario> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;

        public AdminController(
            UserManager<Usuario> userManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        // ==========================================
        // PANEL PRINCIPAL
        // ==========================================

        public async Task<IActionResult> Index()
        {
            // ESTADÍSTICAS DE USUARIOS
            ViewBag.TotalUsuarios = await _userManager.Users.CountAsync();
            ViewBag.TotalAdministradores = await ContarPorRol("Administrador");
            ViewBag.TotalGerentes = await ContarPorRol("Gerente");
            ViewBag.TotalEmpleados = await ContarPorRol("Empleado");
            ViewBag.TotalVisitantes = await ContarPorRol("Visitante");

            // ESTADÍSTICAS DE CONTENIDO
            ViewBag.TotalPaises = await _context.Paises.CountAsync();
            ViewBag.TotalCategorias = await _context.Categorias.CountAsync();
            ViewBag.TotalDestinos = await _context.Destinos.CountAsync();

            ViewBag.DestinosActivos = await _context.Destinos
                .CountAsync(d => d.Activo);

            // ESTADÍSTICAS DE SOLICITUDES
            ViewBag.TotalSolicitudes = await _context.SolicitudesVisita
                .CountAsync();

            ViewBag.SolicitudesPendientes = await _context.SolicitudesVisita
                .CountAsync(s => s.Estado == "Pendiente");

            // ESTADÍSTICAS DE PAGOS
            ViewBag.TotalPagos = await _context.PagosVisita
                .CountAsync();

            ViewBag.PagosPendientes = await _context.PagosVisita
                .CountAsync(p => p.Estado == "Pendiente");

            return View();
        }

        // ==========================================
        // MOSTRAR TODOS LOS USUARIOS
        // ==========================================

        public async Task<IActionResult> Usuarios()
        {
            var usuarios = await _userManager.Users
                .OrderBy(u => u.NombreCompleto)
                .ToListAsync();

            var resultado = new List<UsuarioAdminViewModel>();

            foreach (var usuario in usuarios)
            {
                var roles = await _userManager.GetRolesAsync(usuario);

                resultado.Add(new UsuarioAdminViewModel
                {
                    Id = usuario.Id,
                    NombreCompleto = usuario.NombreCompleto,
                    Correo = usuario.Email ?? "",
                    Rol = roles.FirstOrDefault() ?? "Sin rol",
                    Activo = usuario.Activo
                });
            }

            return View(resultado);
        }

        // ==========================================
        // CREAR USUARIO
        // ==========================================

        [HttpGet]
        public IActionResult CrearUsuario()
        {
            CargarRoles();
            return View(new UsuarioAdminViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearUsuario(
            UsuarioAdminViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                CargarRoles();
                return View(modelo);
            }

            if (modelo.Rol == "Administrador" ||
                modelo.Rol == "Visitante")
            {
                ModelState.AddModelError(
                    "Rol",
                    "Solo puedes crear cuentas de Gerente o Empleado desde este formulario.");

                CargarRoles();
                return View(modelo);
            }

            if (modelo.Rol != "Gerente" &&
                modelo.Rol != "Empleado")
            {
                ModelState.AddModelError(
                    "Rol",
                    "El rol seleccionado no es válido.");

                CargarRoles();
                return View(modelo);
            }

            var existente = await _userManager.FindByEmailAsync(
                modelo.Correo);

            if (existente != null)
            {
                ModelState.AddModelError(
                    "Correo",
                    "Este correo ya está registrado.");

                CargarRoles();
                return View(modelo);
            }

            var usuario = new Usuario
            {
                UserName = modelo.Correo,
                Email = modelo.Correo,
                NombreCompleto = modelo.NombreCompleto,
                FechaRegistro = DateTime.Now,
                EmailConfirmed = true,
                Activo = modelo.Activo
            };

            var resultado = await _userManager.CreateAsync(
                usuario, modelo.Contrasena ?? "");

            if (!resultado.Succeeded)
            {
                foreach (var error in resultado.Errors)
                    ModelState.AddModelError("", error.Description);

                CargarRoles();
                return View(modelo);
            }

            var asignacion = await _userManager.AddToRoleAsync(
                usuario, modelo.Rol);

            if (!asignacion.Succeeded)
            {
                await _userManager.DeleteAsync(usuario);

                ModelState.AddModelError(
                    "",
                    "No se pudo asignar el rol.");

                CargarRoles();
                return View(modelo);
            }

            TempData["Mensaje"] =
                "Usuario creado correctamente.";

            return RedirectToAction(nameof(Usuarios));
        }

        // ==========================================
        // EDITAR USUARIO
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> EditarUsuario(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var usuario = await _userManager.FindByIdAsync(id);

            if (usuario == null)
                return NotFound();

            var roles = await _userManager.GetRolesAsync(usuario);

            var modelo = new UsuarioAdminViewModel
            {
                Id = usuario.Id,
                NombreCompleto = usuario.NombreCompleto,
                Correo = usuario.Email ?? "",
                Rol = roles.FirstOrDefault() ?? "Visitante",
                Activo = usuario.Activo
            };

            CargarRoles();

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarUsuario(
            UsuarioAdminViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                CargarRoles();
                return View(modelo);
            }

            var usuario = await _userManager.FindByIdAsync(
                modelo.Id ?? "");

            if (usuario == null)
                return NotFound();

            var rolesActuales = await _userManager.GetRolesAsync(usuario);

            if (rolesActuales.Contains("Administrador") &&
                modelo.Rol != "Administrador")
            {
                ModelState.AddModelError(
                    "Rol",
                    "No se puede cambiar el rol de una cuenta de administrador desde este formulario.");

                CargarRoles();
                return View(modelo);
            }

            if (modelo.Rol == "Administrador")
            {
                ModelState.AddModelError(
                    "Rol",
                    "No se puede asignar el rol de administrador desde este formulario.");

                CargarRoles();
                return View(modelo);
            }

            if (modelo.Rol != "Gerente" &&
                modelo.Rol != "Empleado" &&
                modelo.Rol != "Visitante")
            {
                ModelState.AddModelError(
                    "Rol",
                    "El rol seleccionado no es válido.");

                CargarRoles();
                return View(modelo);
            }

            var correoExistente = await _userManager.FindByEmailAsync(
                modelo.Correo);

            if (correoExistente != null &&
                correoExistente.Id != usuario.Id)
            {
                ModelState.AddModelError(
                    "Correo",
                    "Este correo ya pertenece a otra cuenta.");

                CargarRoles();
                return View(modelo);
            }

            usuario.NombreCompleto = modelo.NombreCompleto;
            usuario.Email = modelo.Correo;
            usuario.UserName = modelo.Correo;
            usuario.Activo = modelo.Activo;

            var actualizacion = await _userManager.UpdateAsync(usuario);

            if (!actualizacion.Succeeded)
            {
                foreach (var error in actualizacion.Errors)
                    ModelState.AddModelError("", error.Description);

                CargarRoles();
                return View(modelo);
            }

            var rolesNuevos = await _userManager.GetRolesAsync(usuario);

            if (!rolesNuevos.Contains(modelo.Rol))
            {
                if (rolesNuevos.Any())
                {
                    var quitarRoles =
                        await _userManager.RemoveFromRolesAsync(
                            usuario, rolesNuevos);

                    if (!quitarRoles.Succeeded)
                    {
                        TempData["Error"] =
                            "Se actualizaron los datos, pero no se pudieron modificar los roles.";

                        return RedirectToAction(nameof(Usuarios));
                    }
                }

                var agregarRol = await _userManager.AddToRoleAsync(
                    usuario, modelo.Rol);

                if (!agregarRol.Succeeded)
                {
                    TempData["Error"] =
                        "Se actualizaron los datos, pero no se pudo asignar el nuevo rol.";

                    return RedirectToAction(nameof(Usuarios));
                }
            }

            TempData["Mensaje"] =
                "Usuario actualizado correctamente.";

            return RedirectToAction(nameof(Usuarios));
        }

        // ==========================================
        // ACTIVAR O DESACTIVAR CUENTA
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);

            if (usuario == null)
                return NotFound();

            var roles = await _userManager.GetRolesAsync(usuario);

            if (roles.Contains("Administrador"))
            {
                TempData["Error"] =
                    "No puedes desactivar una cuenta de administrador desde aquí.";

                return RedirectToAction(nameof(Usuarios));
            }

            usuario.Activo = !usuario.Activo;

            var resultado = await _userManager.UpdateAsync(usuario);

            TempData[resultado.Succeeded ? "Mensaje" : "Error"] =
                resultado.Succeeded
                    ? "Estado actualizado correctamente."
                    : "No se pudo actualizar el estado.";

            return RedirectToAction(nameof(Usuarios));
        }

        // ==========================================
        // ELIMINAR USUARIO PERMANENTEMENTE
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarUsuario(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                TempData["Error"] =
                    "No se recibió un usuario válido.";

                return RedirectToAction(nameof(Usuarios));
            }

            var usuario = await _userManager.FindByIdAsync(id);

            if (usuario == null)
            {
                TempData["Error"] =
                    "El usuario que intentas eliminar no existe.";

                return RedirectToAction(nameof(Usuarios));
            }

            // Evitar eliminar la propia cuenta
            var usuarioActualId = _userManager.GetUserId(User);

            if (usuario.Id == usuarioActualId)
            {
                TempData["Error"] =
                    "No puedes eliminar tu propia cuenta.";

                return RedirectToAction(nameof(Usuarios));
            }

            // Proteger todas las cuentas de administrador
            var roles = await _userManager.GetRolesAsync(usuario);

            if (roles.Contains("Administrador"))
            {
                TempData["Error"] =
                    "No puedes eliminar una cuenta de administrador.";

                return RedirectToAction(nameof(Usuarios));
            }

            // Eliminar permanentemente mediante Identity
            var resultado = await _userManager.DeleteAsync(usuario);

            if (resultado.Succeeded)
            {
                TempData["Mensaje"] =
                    "La cuenta del usuario fue eliminada permanentemente.";
            }
            else
            {
                TempData["Error"] =
                    "No se pudo eliminar la cuenta.";

                foreach (var error in resultado.Errors)
                {
                    TempData["Error"] += " " + error.Description;
                }
            }

            return RedirectToAction(nameof(Usuarios));
        }

        // ==========================================
        // CONTAR USUARIOS POR ROL
        // ==========================================

        private async Task<int> ContarPorRol(string rol)
        {
            if (!await _roleManager.RoleExistsAsync(rol))
                return 0;

            var usuarios = await _userManager.GetUsersInRoleAsync(rol);

            return usuarios.Count;
        }

        // ==========================================
        // ROLES PERMITIDOS EN LOS FORMULARIOS
        // ==========================================

        private void CargarRoles()
        {
            ViewBag.Roles = new List<string>
            {
                "Gerente",
                "Empleado",
                "Visitante"
            };
        }
    }
}
