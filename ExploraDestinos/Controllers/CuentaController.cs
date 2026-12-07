
using ExploraDestinos.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ExploraDestinos.Controllers
{
    public class CuentaController : Controller
    {
        private readonly UserManager<Usuario> _userManager;
        private readonly SignInManager<Usuario> _signInManager;
        private readonly IWebHostEnvironment _environment;

        public CuentaController(
            UserManager<Usuario> userManager,
            SignInManager<Usuario> signInManager,
            IWebHostEnvironment environment)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _environment = environment;
        }

        // ==========================================
        // REGISTRO DE USUARIOS
        // ==========================================

        [HttpGet]
        public IActionResult Registro()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(RegistroViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            var usuario = new Usuario
            {
                NombreCompleto = modelo.NombreCompleto,
                UserName = modelo.Correo,
                Email = modelo.Correo,
                FechaRegistro = DateTime.Now,
                Activo = true
            };

            var resultado = await _userManager.CreateAsync(
                usuario, modelo.Contrasena);

            if (resultado.Succeeded)
            {
                var asignacion = await _userManager.AddToRoleAsync(
                    usuario, "Visitante");

                if (!asignacion.Succeeded)
                {
                    await _userManager.DeleteAsync(usuario);

                    foreach (var error in asignacion.Errors)
                        ModelState.AddModelError(string.Empty, error.Description);

                    return View(modelo);
                }

                await _signInManager.SignInAsync(usuario, false);

                return RedirectToAction("Index", "Home");
            }

            foreach (var error in resultado.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(modelo);
        }

        // ==========================================
        // INICIO DE SESIÓN
        // ==========================================

        [HttpGet]
        public IActionResult IniciarSesion()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IniciarSesion(LoginViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            var usuario = await _userManager.FindByEmailAsync(modelo.Correo);

            if (usuario == null || !usuario.Activo)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Tu cuenta no está disponible o los datos son incorrectos.");

                return View(modelo);
            }

            var resultado = await _signInManager.PasswordSignInAsync(
                usuario.UserName!,
                modelo.Contrasena,
                modelo.Recordarme,
                lockoutOnFailure: true);

            if (resultado.Succeeded)
            {
                if (await _userManager.IsInRoleAsync(usuario, "Administrador"))
                    return RedirectToAction("Index", "Admin");

                if (await _userManager.IsInRoleAsync(usuario, "Visitante"))
                    return RedirectToAction("Index", "Home");

                if (await _userManager.IsInRoleAsync(usuario, "Gerente"))
                    return RedirectToAction("Index", "Home");

                if (await _userManager.IsInRoleAsync(usuario, "Empleado"))
                    return RedirectToAction("Index", "Home");

                await _signInManager.SignOutAsync();

                ModelState.AddModelError(
                    string.Empty,
                    "Esta cuenta no tiene un rol autorizado.");

                return View(modelo);
            }

            ModelState.AddModelError(
                string.Empty,
                "Correo o contraseña incorrectos.");

            return View(modelo);
        }

        // ==========================================
        // MOSTRAR PERFIL
        // ==========================================

        [Authorize(Roles = "Administrador,Visitante")]
        [HttpGet]
        public async Task<IActionResult> Perfil()
        {
            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null || !usuario.Activo)
            {
                await _signInManager.SignOutAsync();
                return RedirectToAction("IniciarSesion");
            }

            var modelo = new PerfilViewModel
            {
                NombreCompleto = usuario.NombreCompleto,
                Correo = usuario.Email ?? string.Empty,
                FechaRegistro = usuario.FechaRegistro,
                FotoPerfilUrl = usuario.FotoPerfilUrl,
                FotoPortadaUrl = usuario.FotoPortadaUrl
            };

            return View(modelo);
        }

        // ==========================================
        // EDITAR NOMBRE Y CORREO DEL PERFIL
        // ==========================================

        [Authorize(Roles = "Administrador,Visitante")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarPerfil(PerfilViewModel modelo)
        {
            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null || !usuario.Activo)
            {
                await _signInManager.SignOutAsync();
                return RedirectToAction("IniciarSesion");
            }

            // Conservar las fotografías y la fecha del usuario.
            modelo.FechaRegistro = usuario.FechaRegistro;
            modelo.FotoPerfilUrl = usuario.FotoPerfilUrl;
            modelo.FotoPortadaUrl = usuario.FotoPortadaUrl;

            if (!ModelState.IsValid)
                return View("Perfil", modelo);

            var nuevoNombre = modelo.NombreCompleto.Trim();
            var nuevoCorreo = modelo.Correo.Trim();

            // Comprobar si otro usuario ya utiliza ese correo.
            var usuarioConCorreo = await _userManager.FindByEmailAsync(nuevoCorreo);

            if (usuarioConCorreo != null && usuarioConCorreo.Id != usuario.Id)
            {
                ModelState.AddModelError(
                    nameof(modelo.Correo),
                    "Este correo electrónico ya está registrado.");

                return View("Perfil", modelo);
            }

            usuario.NombreCompleto = nuevoNombre;
            usuario.Email = nuevoCorreo;
            usuario.UserName = nuevoCorreo;

            var resultado = await _userManager.UpdateAsync(usuario);

            if (!resultado.Succeeded)
            {
                foreach (var error in resultado.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                return View("Perfil", modelo);
            }

            // Actualizar la sesión con los datos nuevos.
            await _signInManager.RefreshSignInAsync(usuario);

            TempData["MensajePerfil"] =
                "Tus datos personales se actualizaron correctamente.";

            return RedirectToAction("Perfil");
        }

        // ==========================================
        // ACTUALIZAR FOTO DE PERFIL
        // ==========================================

        [Authorize(Roles = "Administrador,Visitante")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarFotoPerfil(IFormFile archivo)
        {
            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null || !usuario.Activo)
            {
                await _signInManager.SignOutAsync();
                return RedirectToAction("IniciarSesion");
            }

            if (!ImagenValida(archivo))
            {
                TempData["ErrorPerfil"] =
                    "Selecciona una imagen JPG, PNG o WEBP de máximo 5 MB.";

                return RedirectToAction("Perfil");
            }

            var rutaNueva = await GuardarImagenAsync(archivo!, "perfiles");
            var fotoAnterior = usuario.FotoPerfilUrl;

            usuario.FotoPerfilUrl = rutaNueva;

            var resultado = await _userManager.UpdateAsync(usuario);

            if (!resultado.Succeeded)
            {
                EliminarImagenAnterior(rutaNueva, "perfiles");

                TempData["ErrorPerfil"] =
                    "No se pudo actualizar la foto de perfil.";

                return RedirectToAction("Perfil");
            }

            EliminarImagenAnterior(fotoAnterior, "perfiles");

            TempData["MensajePerfil"] =
                "¡Foto de perfil actualizada correctamente!";

            return RedirectToAction("Perfil");
        }

        // ==========================================
        // ACTUALIZAR FOTO DE PORTADA
        // ==========================================

        [Authorize(Roles = "Administrador,Visitante")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarFotoPortada(IFormFile archivo)
        {
            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null || !usuario.Activo)
            {
                await _signInManager.SignOutAsync();
                return RedirectToAction("IniciarSesion");
            }

            if (!ImagenValida(archivo))
            {
                TempData["ErrorPerfil"] =
                    "Selecciona una imagen JPG, PNG o WEBP de máximo 5 MB.";

                return RedirectToAction("Perfil");
            }

            var rutaNueva = await GuardarImagenAsync(archivo!, "portadas");
            var fotoAnterior = usuario.FotoPortadaUrl;

            usuario.FotoPortadaUrl = rutaNueva;

            var resultado = await _userManager.UpdateAsync(usuario);

            if (!resultado.Succeeded)
            {
                EliminarImagenAnterior(rutaNueva, "portadas");

                TempData["ErrorPerfil"] =
                    "No se pudo actualizar la foto de portada.";

                return RedirectToAction("Perfil");
            }

            EliminarImagenAnterior(fotoAnterior, "portadas");

            TempData["MensajePerfil"] =
                "¡Foto de portada actualizada correctamente!";

            return RedirectToAction("Perfil");
        }

        // ==========================================
        // VALIDAR IMÁGENES
        // ==========================================

        private bool ImagenValida(IFormFile? archivo)
        {
            if (archivo == null || archivo.Length == 0)
                return false;

            const long limite = 5 * 1024 * 1024;

            if (archivo.Length > limite)
                return false;

            var extensiones = new[]
            {
                ".jpg", ".jpeg", ".png", ".webp"
            };

            var extension = Path.GetExtension(
                archivo.FileName).ToLowerInvariant();

            var tipos = new[]
            {
                "image/jpeg",
                "image/png",
                "image/webp"
            };

            return extensiones.Contains(extension) &&
                   tipos.Contains(archivo.ContentType.ToLowerInvariant());
        }

        // ==========================================
        // GUARDAR IMÁGENES
        // ==========================================

        private async Task<string> GuardarImagenAsync(
            IFormFile archivo,
            string carpetaPermitida)
        {
            var carpeta = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                carpetaPermitida);

            Directory.CreateDirectory(carpeta);

            var extension = Path.GetExtension(
                archivo.FileName).ToLowerInvariant();

            var nombreArchivo = $"{Guid.NewGuid()}{extension}";

            var rutaCompleta = Path.Combine(carpeta, nombreArchivo);

            await using (var stream = new FileStream(
                rutaCompleta, FileMode.CreateNew))
            {
                await archivo.CopyToAsync(stream);
            }

            return $"/uploads/{carpetaPermitida}/{nombreArchivo}";
        }

        // ==========================================
        // ELIMINAR IMAGEN ANTERIOR
        // ==========================================

        private void EliminarImagenAnterior(
            string? ruta,
            string carpetaPermitida)
        {
            if (string.IsNullOrWhiteSpace(ruta))
                return;

            var prefijo = $"/uploads/{carpetaPermitida}/";

            if (!ruta.StartsWith(prefijo, StringComparison.Ordinal))
                return;

            var nombre = ruta.Substring(prefijo.Length);

            if (nombre != Path.GetFileName(nombre))
                return;

            var carpeta = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                carpetaPermitida);

            var rutaCompleta = Path.Combine(carpeta, nombre);

            if (System.IO.File.Exists(rutaCompleta))
                System.IO.File.Delete(rutaCompleta);
        }

        // ==========================================
        // CERRAR SESIÓN
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CerrarSesion()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Index", "Home");
        }

        // ==========================================
        // ACCESO DENEGADO
        // ==========================================

        [HttpGet]
        public IActionResult AccesoDenegado()
        {
            return View();
        }
    }

    // ==========================================
    // MODELO DE REGISTRO
    // ==========================================

    public class RegistroViewModel
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(150)]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Ingresa un correo válido")]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        public string Contrasena { get; set; } = string.Empty;
    }

    // ==========================================
    // MODELO DE INICIO DE SESIÓN
    // ==========================================

    public class LoginViewModel
    {
        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Ingresa un correo válido")]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        public string Contrasena { get; set; } = string.Empty;

        public bool Recordarme { get; set; }
    }

    // ==========================================
    // MODELO DEL PERFIL
    // ==========================================

    public class PerfilViewModel
    {
        [Required(ErrorMessage = "El nombre completo es obligatorio.")]
        [StringLength(150)]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingresa un correo válido.")]
        public string Correo { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; }

        public string? FotoPerfilUrl { get; set; }

        public string? FotoPortadaUrl { get; set; }
    }
}
