using GestionUsuarios.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionUsuarios.Infrastructure.Data;

/// <summary>
/// Contexto de base de datos (Entity Framework Core / SQL Server).
///
/// Convención de nombres: las propiedades de la entidad usan PascalCase (C#),
/// mientras que la tabla y las columnas se mapean a <c>snake_case</c> minúsculas,
/// tal como exigen los estándares del proyecto.
///
/// Los datos de prueba NO se siembran desde aquí: la única fuente es
/// GestionUsuarios.Infrastructure/Scripts/InitDatabase.sql (ejecutar manualmente).
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigurarUsuario(modelBuilder);
    }

    /// <summary>Configura el mapeo de la entidad Usuario a la tabla <c>usuarios</c>.</summary>
    private static void ConfigurarUsuario(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("usuarios");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.NombreUsuario).IsUnique();

            // --- Identificación y credenciales ---
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.NombreUsuario).HasColumnName("nombre_usuario").IsRequired().HasMaxLength(50);
            entity.Property(e => e.Contrasena).HasColumnName("contrasena").IsRequired().HasMaxLength(256);

            // --- Datos personales ---
            entity.Property(e => e.Nombres).HasColumnName("nombres").IsRequired().HasMaxLength(100);
            entity.Property(e => e.ApellidoPaterno).HasColumnName("apellido_paterno").IsRequired().HasMaxLength(100);
            entity.Property(e => e.ApellidoMaterno).HasColumnName("apellido_materno").IsRequired().HasMaxLength(100);
            entity.Property(e => e.TipoDocumento).HasColumnName("tipo_documento").HasMaxLength(20);
            entity.Property(e => e.NumeroDocumento).HasColumnName("numero_documento").HasMaxLength(20);
            entity.Property(e => e.Sexo).HasColumnName("sexo").HasMaxLength(20);
            entity.Property(e => e.Nacionalidad).HasColumnName("nacionalidad").HasMaxLength(100);
            entity.Property(e => e.FechaNacimiento).HasColumnName("fecha_nacimiento").HasColumnType("date");

            // --- Contacto ---
            entity.Property(e => e.CorreoInstitucional).HasColumnName("correo_institucional").HasMaxLength(200);
            entity.Property(e => e.CorreoSecundario).HasColumnName("correo_secundario").HasMaxLength(200);
            entity.Property(e => e.TelefonoMovil).HasColumnName("telefono_movil").HasMaxLength(20);

            // --- Datos laborales ---
            entity.Property(e => e.Cargo).HasColumnName("cargo").HasMaxLength(200);
            entity.Property(e => e.Dependencia).HasColumnName("dependencia").HasMaxLength(200);
            entity.Property(e => e.TipoContratacion).HasColumnName("tipo_contratacion").HasMaxLength(50);
            entity.Property(e => e.FechaContratacion).HasColumnName("fecha_contratacion").HasColumnType("date");

            // --- Control de acceso y estado ---
            entity.Property(e => e.Estado).HasColumnName("estado").HasMaxLength(20).HasDefaultValue(EstadoUsuario.Activo);
            entity.Property(e => e.IntentosLogin).HasColumnName("intentos_login").HasDefaultValue(0);
            entity.Property(e => e.FechaBloqueo).HasColumnName("fecha_bloqueo");
            entity.Property(e => e.CuentaActivada).HasColumnName("cuenta_activada").HasDefaultValue(false);

            // --- Auditoría ---
            entity.Property(e => e.FechaCreacion).HasColumnName("fecha_creacion");
            entity.Property(e => e.FechaModificacion).HasColumnName("fecha_modificacion");

            // Propiedades calculadas (no se persisten)
            entity.Ignore(e => e.NombreCompleto);
            entity.Ignore(e => e.EstaBloqueada);
        });
    }
}
