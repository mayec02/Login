using GestionUsuarios.Core.Interfaces;
using GestionUsuarios.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GestionUsuarios.Web.Controllers;

/// <summary>
/// Controlador para autenticación: Login, Logout, Activación de cuenta, Cuenta bloqueada.
/// </summary>
public class AccountController : Controller
{
    private readonly IAuthService _authService;
    private readonly IUsuarioRepository _repository;

    public AccountController(IAuthService authService, IUsuarioRepository repository)
    {
        _authService = authService;
        _repository = repository;
    }

    [HttpGet]
    public IActionResult Index() => RedirectToAction("Login");

    [HttpGet]
    public IActionResult Login(string? returnUrl = null, bool expired = false)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Profile");

        if (expired)
        {
            TempData["SessionExpired"] = true;
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _authService.ValidateCredentialsAsync(model.NombreUsuario, model.Contrasena);

        if (result.IsBlocked)
        {
            return RedirectToAction("Blocked");
        }

        if (result.NeedsActivation && result.UserId.HasValue)
        {
            TempData["UserId"] = result.UserId.Value;
            return RedirectToAction("Activate");
        }

        if (!result.Success)
        {
            model.ErrorMessage = result.ErrorMessage;
            model.FailedAttempts = result.FailedAttempts;
            model.InvalidUsername = result.InvalidUsername;
            model.InvalidPassword = result.InvalidPassword;
            model.RemainingAttempts = result.RemainingAttempts;
            return View(model);
        }

        // Crear cookie de autenticación
        var user = await _repository.GetByIdAsync(result.UserId!.Value);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user!.Id.ToString()),
            new(ClaimTypes.Name, user.NombreCompleto),
            new("NombreUsuario", user.NombreUsuario),
            new("Cargo", user.Cargo ?? "")
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = model.RecordarCredenciales,
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(SessionSettings.TimeoutMinutes)
            });

        return RedirectToAction("Index", "Profile");
    }

    [HttpGet]
    public async Task<IActionResult> Activate()
    {
        if (TempData["UserId"] is not int userId)
            return RedirectToAction("Login");

        var user = await _repository.GetByIdAsync(userId);
        if (user == null)
            return RedirectToAction("Login");

        ViewBag.UserId = userId;
        ViewBag.Nombres = user.Nombres;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ActivateConfirm(int userId)
    {
        await _authService.ActivateAccountAsync(userId);
        TempData["ActivationSuccess"] = "Su cuenta ha sido activada exitosamente. Ahora puede iniciar sesión.";
        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult Blocked()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }
}
