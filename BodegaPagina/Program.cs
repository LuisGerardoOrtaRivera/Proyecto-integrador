using BodegaPagina.Data;
using BodegaPagina.Models;
using BodegaPagina.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Cadena de conexión desde appsettings.Development.json / configuración (sin secretos en código)
var connectionString = builder.Configuration.GetConnectionString("Bodega")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'ConnectionStrings:Bodega'.");

builder.Services.AddDbContext<BodegaAurreraContext>(options =>
    options.UseSqlServer(connectionString));

// Seguridad: PasswordHasher + Cookie Authentication
builder.Services.AddScoped<IPasswordHasher<UsuarioSistema>, PasswordHasher<UsuarioSistema>>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<CatalogoLookupService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.Name = "Bodegamax.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        // SameAsRequest permite operar por HTTP en red local (celular/tablet) sin fallar por certificado
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();
builder.Services.AddAntiforgery(options =>
{
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Soporte de comandos CLI (seed-users, reset-password) antes de iniciar Kestrel
if (args.Length > 0 && args[0] is "seed-users" or "reset-password")
{
    var exitCode = await DbInitializer.EjecutarComandoAsync(app.Services, args);
    Environment.ExitCode = exitCode;
    return;
}

// Manejo global de errores y logging estructurado
app.UseExceptionHandler("/Home/Error");

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

// Nota: En la demo sobre red local se usa HTTP (http://0.0.0.0:5000); no redirigimos a HTTPS.
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
