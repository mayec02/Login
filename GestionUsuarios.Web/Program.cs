using GestionUsuarios.Core.Interfaces;
using GestionUsuarios.Core.Services;
using GestionUsuarios.Infrastructure.Data;
using GestionUsuarios.Infrastructure.Repositories;
using GestionUsuarios.Infrastructure.Services;
using GestionUsuarios.Web;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuración local de máquina (no versionada - ver appsettings.Local.json.example).
// Tiene la prioridad más alta, así que sobrescribe cualquier valor de appsettings.json.
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

// Add services to the container
builder.Services.AddControllersWithViews();

// Contexto de base de datos - SQL Server (LocalDB para desarrollo local)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Dependency Injection - Separación back-end
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();

// Notificaciones por correo (bloqueo de cuenta). Credenciales reales en appsettings.Local.json.
var emailSettings = builder.Configuration.GetSection("EmailSettings").Get<EmailSettings>() ?? new EmailSettings();
builder.Services.AddSingleton(emailSettings);
builder.Services.AddScoped<IEmailService, SmtpEmailService>();

// Authentication with cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(SessionSettings.TimeoutMinutes);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    });

var app = builder.Build();

// Crear la base de datos y la tabla 'usuarios' si no existen (solo estructura).
// Los usuarios de prueba se cargan aparte, ejecutando InitDatabase.sql una vez.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        context.Database.EnsureCreated();
    }
    catch (Exception ex)
    {
        Console.WriteLine();
        Console.WriteLine("======================================================================");
        Console.WriteLine(" No se pudo conectar con SQL Server LocalDB.");
        Console.WriteLine(" Verifica que 'MSSQLLocalDB' esté instalado y en ejecución:");
        Console.WriteLine("     sqllocaldb info");
        Console.WriteLine("     sqllocaldb start MSSQLLocalDB");
        Console.WriteLine(" Detalle: " + ex.Message);
        Console.WriteLine("======================================================================");
        throw;
    }
}

// Configure the HTTP request pipeline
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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Index}/{id?}");

app.Run();
