using System.Net;
using System.Net.Mail;
using GestionUsuarios.Core.Interfaces;

namespace GestionUsuarios.Infrastructure.Services;

/// <summary>
/// Envía correos reales vía SMTP (por ejemplo, Gmail). Requiere que
/// EmailSettings.SenderEmail / SenderPassword estén configurados en
/// appsettings.Local.json; si no lo están, SendMailAsync fallará y
/// AuthService captura ese error sin bloquear el flujo de login.
/// </summary>
public class SmtpEmailService : IEmailService
{
    private readonly EmailSettings _settings;

    public SmtpEmailService(EmailSettings settings)
    {
        _settings = settings;
    }

    public async Task SendAccountBlockedEmailAsync(string toEmail, string nombreCompleto)
    {
        using var client = new SmtpClient(_settings.Host, _settings.Port)
        {
            EnableSsl = _settings.EnableSsl,
            Credentials = new NetworkCredential(_settings.SenderEmail, _settings.SenderPassword)
        };

        using var message = new MailMessage
        {
            From = new MailAddress(_settings.SenderEmail, _settings.SenderName),
            Subject = "Su cuenta ha sido bloqueada",
            Body =
                $"Hola {nombreCompleto},\n\n" +
                "Su cuenta ha sido bloqueada temporalmente por múltiples intentos fallidos de inicio de sesión.\n" +
                "Si desea desbloquearla, por favor comuníquese con el área de soporte.\n\n" +
                "Gestión de Usuarios - CEPLAN",
            IsBodyHtml = false
        };
        message.To.Add(toEmail);

        await client.SendMailAsync(message);
    }
}
