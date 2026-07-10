-- =====================================================================
--  Gestión de Usuarios — CEPLAN
--  Script de inicialización de base de datos (SQL Server / LocalDB)
-- ---------------------------------------------------------------------
--  Esta es la ÚNICA fuente de los usuarios de prueba. La aplicación crea
--  la base de datos y la tabla 'usuarios' automáticamente al arrancar
--  (EnsureCreated en Program.cs), pero SIN datos. Ejecuta este script una
--  vez (SSMS, Azure Data Studio o sqlcmd) para poder iniciar sesión.
--
--  Convención: nombres de tabla y columnas en minúscula y snake_case.
-- =====================================================================

-- 1) Crear la base de datos si no existe
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'gestion_usuarios')
BEGIN
    CREATE DATABASE gestion_usuarios;
END
GO

USE gestion_usuarios;
GO

-- 2) Crear la tabla de usuarios
IF OBJECT_ID('dbo.usuarios', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.usuarios (
        id                  INT IDENTITY(1,1) PRIMARY KEY,
        nombre_usuario      NVARCHAR(50)  NOT NULL,
        contrasena          NVARCHAR(256) NOT NULL,
        nombres             NVARCHAR(100) NOT NULL,
        apellido_paterno    NVARCHAR(100) NOT NULL,
        apellido_materno    NVARCHAR(100) NOT NULL,
        tipo_documento      NVARCHAR(20)  NULL,
        numero_documento    NVARCHAR(20)  NULL,
        sexo                NVARCHAR(20)  NULL,
        nacionalidad        NVARCHAR(100) NULL,
        fecha_nacimiento    DATE          NULL,
        correo_institucional NVARCHAR(200) NULL,
        correo_secundario   NVARCHAR(200) NULL,
        telefono_movil      NVARCHAR(20)  NULL,
        cargo               NVARCHAR(200) NULL,
        dependencia         NVARCHAR(200) NULL,
        tipo_contratacion   NVARCHAR(50)  NULL,
        fecha_contratacion  DATE          NULL,
        estado              NVARCHAR(20)  NOT NULL DEFAULT 'Activo',
        intentos_login      INT           NOT NULL DEFAULT 0,
        fecha_bloqueo       DATETIME2     NULL,
        cuenta_activada     BIT           NOT NULL DEFAULT 0,
        fecha_creacion      DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
        fecha_modificacion  DATETIME2     NULL,
        CONSTRAINT uq_usuarios_nombre_usuario UNIQUE (nombre_usuario)
    );
END
GO

-- 3) Insertar usuarios de prueba (solo si la tabla está vacía)
--    Las contraseñas se almacenan como hash SHA-256 en Base64.
--      admin      / Admin123
--      nuevo      / Nuevo123
--      bloqueado  / Bloqueado123
IF NOT EXISTS (SELECT 1 FROM dbo.usuarios)
BEGIN
    INSERT INTO dbo.usuarios
        (nombre_usuario, contrasena, nombres, apellido_paterno, apellido_materno,
         tipo_documento, numero_documento, sexo, nacionalidad, fecha_nacimiento,
         correo_institucional, correo_secundario, telefono_movil,
         cargo, dependencia, tipo_contratacion, fecha_contratacion,
         estado, intentos_login, fecha_bloqueo, cuenta_activada, fecha_creacion)
    VALUES
        -- 1) Usuario ACTIVO (login directo al perfil)
        ('admin', 'O2Esdae1BIpDX7bsgeUv+S1teVqLWpwXBw9qY8l6U7I=',
         'Maryangeles', 'Contreras', 'Silva',
         'DNI', '07078078', 'Femenino', 'Peruana', '1944-04-01',
         'maryangelescontreras1@gmail.com', NULL, '+51 999 999 999',
         'Administrador de Recursos', '011 Ministerio de Salud', 'CAS', '2015-03-09',
         'Activo', 0, NULL, 1, '2024-01-01'),

        -- 2) Usuario NUEVO (requiere activación de cuenta)
        ('nuevo', 'bxOfVegsH7rh0PUiecQOuMW8UClsn0WyJbOhVkYciig=',
         'Carlos', 'García', 'López',
         'DNI', '12345678', 'Masculino', 'Peruana', '1995-08-20',
         'cgarcia@minsa.gob.pe', NULL, '+51 912 345 678',
         'Analista', 'Oficina de Evaluación', 'CAS', '2024-06-01',
         'Activo', 0, NULL, 0, '2024-06-01'),

        -- 3) Usuario BLOQUEADO (alcanzó el máximo de intentos fallidos)
        ('bloqueado', 'czHukxlHGzyvZPExJ0RdaAAr+2gS9ihIEZujRnmge0M=',
         'María', 'Torres', 'Ruiz',
         'DNI', '87654321', 'Femenino', 'Peruana', '1988-03-10',
         'mtorres@minsa.gob.pe', NULL, '+51 998 765 432',
         'Supervisor', 'Oficina de Fiscalización', 'CAS', '2020-01-15',
         'Bloqueado', 5, '2024-06-15', 1, '2024-01-15');
END
GO

PRINT 'Base de datos "gestion_usuarios" lista.';
PRINT 'Usuarios de prueba:';
PRINT '   admin      / Admin123      -> cuenta activa (ingreso directo)';
PRINT '   nuevo      / Nuevo123      -> cuenta pendiente de activacion';
PRINT '   bloqueado  / Bloqueado123  -> cuenta bloqueada';
GO
