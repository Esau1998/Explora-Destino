
using ExploraDestinos.Data;
using ExploraDestinos.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var conexion = builder.Configuration.GetConnectionString("ConexionSQL");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        conexion,
        ServerVersion.AutoDetect(conexion)
    ));

// Configuración de cuentas y roles
builder.Services.AddIdentity<Usuario, IdentityRole>(options =>
{
    options.User.RequireUniqueEmail = true;

    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;

    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Configuración de las cookies
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Cuenta/IniciarSesion";
    options.AccessDeniedPath = "/Cuenta/AccesoDenegado";
    options.Cookie.Name = "ExploraDestinos.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

// ==========================================
// CREAR ROLES Y CUENTA DEL ADMINISTRADOR
// ==========================================

using (var scope = app.Services.CreateScope())
{
    var servicios = scope.ServiceProvider;

    var roleManager = servicios
        .GetRequiredService<RoleManager<IdentityRole>>();

    var userManager = servicios
        .GetRequiredService<UserManager<Usuario>>();

    // Crear roles iniciales
    string[] roles =
    {
        "Administrador",
        "Visitante",
        "Gerente",
        "Empleado"
    };

    foreach (var rol in roles)
    {
        if (!await roleManager.RoleExistsAsync(rol))
        {
            var resultadoRol = await roleManager.CreateAsync(
                new IdentityRole(rol));

            if (!resultadoRol.Succeeded)
            {
                throw new Exception("No se pudo crear el rol: " + rol);
            }
        }
    }

    // Leer los datos privados del administrador
    var correo = builder.Configuration[
        "AdministradorInicial:Correo"];

    var contrasena = builder.Configuration[
        "AdministradorInicial:Contrasena"];

    // Crear administrador si todavía no existe
    if (!string.IsNullOrWhiteSpace(correo) &&
        !string.IsNullOrWhiteSpace(contrasena))
    {
        var administrador = await userManager.FindByEmailAsync(correo);

        if (administrador == null)
        {
            administrador = new Usuario
            {
                NombreCompleto = "Administrador principal",
                UserName = correo,
                Email = correo,
                EmailConfirmed = true,
                FechaRegistro = DateTime.Now,
                Activo = true
            };

            var resultado = await userManager.CreateAsync(
                administrador, contrasena);

            if (!resultado.Succeeded)
            {
                var errores = string.Join(
                    ", ",
                    resultado.Errors.Select(e => e.Description));

                throw new Exception(
                    "No se pudo crear el administrador: " + errores);
            }
        }

        // Asignar el rol de administrador
        if (!await userManager.IsInRoleAsync(
            administrador, "Administrador"))
        {
            var asignacion = await userManager.AddToRoleAsync(
                administrador, "Administrador");

            if (!asignacion.Succeeded)
            {
                throw new Exception(
                    "No se pudo asignar el rol de administrador.");
            }
        }
    }
}

// ==========================================
// CONFIGURACIÓN DE LA APLICACIÓN
// ==========================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Comprobar conexión con MySQL
app.MapGet("/prueba-conexion", async (ApplicationDbContext db) =>
{
    try
    {
        var conexionDb = db.Database.GetDbConnection();
        bool conectado = await db.Database.CanConnectAsync();

        return Results.Ok(new
        {
            Conectado = conectado,
            Servidor = conexionDb.DataSource,
            BaseDeDatos = conexionDb.Database
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});

app.Run();
