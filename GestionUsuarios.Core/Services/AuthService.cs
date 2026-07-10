using GestionUsuarios.Core.Entities;
using GestionUsuarios.Core.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace GestionUsuarios.Core.Services;

/// <summary>
/// Implementación del servicio de autenticación con control de intentos fallidos (CVF).
/// Lógica: &lt; 5 intentos → error con mensaje, = 5 intentos → bloqueo de cuenta.
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _repository;
    private readonly IEmailService _emailService;
    private const int MaxFailedAttempts = 5;

    public AuthService(IUsuarioRepository repository, IEmailService emailService)
    {
        _repository = repository;
        _emailService = emailService;
    }

    public async Task<AuthResult> ValidateCredentialsAsync(string nombreUsuario, string contrasena)
    {
        var usuario = await _repository.GetByNombreUsuarioAsync(nombreUsuario);

        if (usuario == null)
        {
            return new AuthResult
            {
                Success = false,
                InvalidUsername = true,
                ErrorMessage = "El usuario ingresado no existe. Verifique sus datos."
            };
        }

        // Verificar si la cuenta está bloqueada
        if (usuario.EstaBloqueada)
        {
            return new AuthResult
            {
                Success = false,
                IsBlocked = true,
                ErrorMessage = "Su cuenta ha sido bloqueada temporalmente por múltiples intentos fallidos."
            };
        }

        // Verificar si la cuenta necesita activación
        if (!usuario.CuentaActivada)
        {
            return new AuthResult
            {
                Success = false,
                NeedsActivation = true,
                UserId = usuario.Id,
                ErrorMessage = "Su cuenta requiere activación."
            };
        }

        // Validar contraseña
        var hashedPassword = HashPassword(contrasena);
        if (usuario.Contrasena != hashedPassword)
        {
            usuario.IntentosLogin++;
            usuario.FechaModificacion = DateTime.UtcNow;

            // CVF = 5 → Bloquear cuenta
            if (usuario.IntentosLogin >= MaxFailedAttempts)
            {
                usuario.Estado = "Bloqueado";
                usuario.FechaBloqueo = DateTime.UtcNow;
                await _repository.UpdateAsync(usuario);

                var destinatario = usuario.CorreoInstitucional ?? usuario.CorreoSecundario;
                if (!string.IsNullOrWhiteSpace(destinatario))
                {
                    try
                    {
                        await _emailService.SendAccountBlockedEmailAsync(destinatario, usuario.NombreCompleto);
                        Console.WriteLine($"[Email] Notificación de bloqueo enviada a {destinatario}.");
                    }
                    catch (Exception ex)
                    {
                        // El bloqueo de la cuenta es lo crítico y ya se guardó;
                        // que el correo falle (sin SMTP configurado, sin internet, etc.)
                        // no debe impedir que el usuario vea la pantalla de bloqueo.
                        Console.WriteLine($"[Email] No se pudo notificar a {destinatario}: {ex.Message}");
                    }
                }

                return new AuthResult
                {
                    Success = false,
                    IsBlocked = true,
                    FailedAttempts = usuario.IntentosLogin,
                    ErrorMessage = "Su cuenta ha sido bloqueada temporalmente debido a múltiples intentos fallidos de inicio de sesión."
                };
            }

            await _repository.UpdateAsync(usuario);

            var remainingAttempts = MaxFailedAttempts - usuario.IntentosLogin;
            return new AuthResult
            {
                Success = false,
                InvalidPassword = true,
                FailedAttempts = usuario.IntentosLogin,
                RemainingAttempts = remainingAttempts,
                ErrorMessage = $"Credenciales inválidas. Le quedan {remainingAttempts} intento(s) antes del bloqueo de cuenta."
            };
        }

        // Login exitoso → resetear intentos fallidos
        usuario.IntentosLogin = 0;
        usuario.FechaModificacion = DateTime.UtcNow;
        await _repository.UpdateAsync(usuario);

        return new AuthResult
        {
            Success = true,
            UserId = usuario.Id
        };
    }

    public async Task<bool> ActivateAccountAsync(int userId)
    {
        var usuario = await _repository.GetByIdAsync(userId);
        if (usuario == null) return false;

        usuario.CuentaActivada = true;
        usuario.FechaModificacion = DateTime.UtcNow;
        await _repository.UpdateAsync(usuario);
        return true;
    }

    public async Task<bool> IsAccountBlockedAsync(string nombreUsuario)
    {
        var usuario = await _repository.GetByNombreUsuarioAsync(nombreUsuario);
        return usuario?.EstaBloqueada ?? false;
    }

    /// <summary>
    /// Genera hash SHA256 de la contraseña.
    /// </summary>
    public static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }
}
