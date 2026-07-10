namespace GestionUsuarios.Core.Interfaces;

/// <summary>
/// Servicio de envío de notificaciones por correo electrónico.
/// </summary>
public interface IEmailService
{
    /// <summary>Notifica al usuario que su cuenta fue bloqueada por intentos fallidos.</summary>
    Task SendAccountBlockedEmailAsync(string toEmail, string nombreCompleto);
}
