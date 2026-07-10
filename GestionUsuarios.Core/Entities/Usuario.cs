namespace GestionUsuarios.Core.Entities;

/// <summary>
/// Entidad de dominio que representa a un usuario del sistema de Gestión de Usuarios.
/// Las propiedades usan PascalCase (convención de C#); el mapeo a columnas
/// <c>snake_case</c> de la base de datos se define en <c>AppDbContext.OnModelCreating</c>.
/// </summary>
public class Usuario
{
    // --- Identificación y credenciales ---
    public int Id { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;

    // --- Datos personales ---
    public string Nombres { get; set; } = string.Empty;
    public string ApellidoPaterno { get; set; } = string.Empty;
    public string ApellidoMaterno { get; set; } = string.Empty;
    public string TipoDocumento { get; set; } = "DNI";
    public string NumeroDocumento { get; set; } = string.Empty;
    public string? Sexo { get; set; }
    public string? Nacionalidad { get; set; }
    public DateTime? FechaNacimiento { get; set; }

    // --- Contacto ---
    public string? CorreoInstitucional { get; set; }
    public string? CorreoSecundario { get; set; }
    public string? TelefonoMovil { get; set; }

    // --- Datos laborales ---
    public string? Cargo { get; set; }
    public string? Dependencia { get; set; }
    public string? TipoContratacion { get; set; }
    public DateTime? FechaContratacion { get; set; }

    // --- Control de acceso y estado ---
    public string Estado { get; set; } = EstadoUsuario.Activo;
    public int IntentosLogin { get; set; } = 0;
    public DateTime? FechaBloqueo { get; set; }
    public bool CuentaActivada { get; set; } = false;

    // --- Auditoría ---
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaModificacion { get; set; }

    /// <summary>Nombre completo formateado como "Apellidos, Nombres".</summary>
    public string NombreCompleto => $"{ApellidoPaterno} {ApellidoMaterno}, {Nombres}";

    /// <summary>Indica si la cuenta está bloqueada.</summary>
    public bool EstaBloqueada => Estado == EstadoUsuario.Bloqueado;
}

/// <summary>
/// Constantes de los posibles estados de una cuenta de usuario.
/// Evita el uso de "magic strings" repartidos por el código.
/// </summary>
public static class EstadoUsuario
{
    public const string Activo = "Activo";
    public const string Bloqueado = "Bloqueado";
    public const string Inactivo = "Inactivo";
}
