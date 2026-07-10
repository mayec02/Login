# Gestión de Usuarios — CEPLAN

Aplicación web de inicio de sesión y perfil de usuario, replicando el diseño de
Figma proporcionado. Incluye validación de credenciales, control de intentos
fallidos con bloqueo de cuenta, activación de cuenta y gestión de sesión por
inactividad.

## Tecnologías

| Área          | Tecnología                                   |
|---------------|----------------------------------------------|
| Framework     | ASP.NET Core 8 (MVC)                          |
| Front-end     | Bootstrap 5 + CSS propio                      |
| Cliente       | JavaScript (validación, toggles, sesión)     |
| Base de datos | SQL Server (LocalDB) con Entity Framework Core|
| Arquitectura  | Clean Architecture (Core / Infrastructure / Web) |

## Estructura del proyecto

```
GestionUsuarios.sln
├── GestionUsuarios.Core            → Dominio: entidades, interfaces, servicios
│   ├── Entities/Usuario.cs
│   ├── Interfaces/                 → IAuthService, IUsuarioRepository
│   └── Services/AuthService.cs     → Lógica de autenticación y bloqueo
├── GestionUsuarios.Infrastructure  → Acceso a datos (EF Core / SQL Server)
│   ├── Data/AppDbContext.cs        → Mapeo snake_case (sin datos de prueba)
│   ├── Repositories/UsuarioRepository.cs
│   └── Scripts/InitDatabase.sql    → Única fuente de los usuarios de prueba
└── GestionUsuarios.Web             → Presentación (MVC)
    ├── Controllers/                → Account, Profile
    ├── Models/ViewModels/
    ├── Views/
    └── wwwroot/                    → css, js, images
```

## Requisitos previos

1. **.NET 8 SDK** — https://dotnet.microsoft.com/download
2. **SQL Server** (Express, Developer o LocalDB — cualquiera funciona).

   Verifica que el servicio esté activo:
   ```powershell
   Get-Service | Where-Object { $_.Name -like '*SQL*' }
   ```
   Debe aparecer `MSSQLSERVER` (instancia por defecto) o `MSSQLLocalDB` en estado `Running`.
   Si está `Stopped`: `Start-Service MSSQLSERVER`.

## Cómo ejecutar

Desde la carpeta raíz del proyecto:

```bash
dotnet restore
dotnet run --project GestionUsuarios.Web
```

Al arrancar, la aplicación **crea automáticamente** la base de datos
`gestion_usuarios` y la tabla `usuarios` — pero vacía, sin datos.

Para poder iniciar sesión, ejecuta **una sola vez** el script con los usuarios
de prueba (`GestionUsuarios.Infrastructure/Scripts/InitDatabase.sql`) contra
esa base de datos, desde SSMS, Azure Data Studio, o por línea de comandos:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -i "GestionUsuarios.Infrastructure\Scripts\InitDatabase.sql"
```

(cambia `(localdb)\MSSQLLocalDB` por tu instancia real si usas otra).

Luego abre en el navegador la URL que muestra la consola
(por ejemplo `https://localhost:5001`).

### Configuración local (variables de entorno)

`GestionUsuarios.Web/appsettings.json` trae un valor **genérico y seguro** para
versionar (`(localdb)\MSSQLLocalDB`), pero cada máquina puede tener SQL Server
en otra instancia (`localhost`, `.\SQLEXPRESS`, etc.). Esa configuración
**específica de tu equipo no debe subirse al repositorio**.

Para tu configuración local:

1. Copia la plantilla de ejemplo:
   ```bash
   cp GestionUsuarios.Web/appsettings.Local.json.example GestionUsuarios.Web/appsettings.Local.json
   ```
2. Edita `appsettings.Local.json` con tu cadena de conexión real, por ejemplo:
   ```json
   "DefaultConnection": "Server=localhost;Database=gestion_usuarios;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
   ```

`appsettings.Local.json` está en `.gitignore` y sobrescribe automáticamente lo
definido en `appsettings.json` (se carga con la prioridad más alta desde
`Program.cs`). **Nunca lo subas al repositorio.**

> Para secretos reales (usuario/contraseña de SQL en vez de autenticación de
> Windows), lo más idiomático en ASP.NET Core es `dotnet user-secrets`, que
> guarda los valores fuera del repositorio por completo. Este proyecto usa
> autenticación integrada de Windows (`Trusted_Connection=True`), así que no
> hay contraseñas que proteger — el archivo `Local` solo evita hardcodear
> configuración específica de cada máquina.

### Correo al bloquear una cuenta

Cuando una cuenta se bloquea (5.º intento fallido), la aplicación intenta enviar
un correo real por SMTP al usuario. Para activarlo, completa en tu
`appsettings.Local.json`:

```json
"EmailSettings": {
  "SenderEmail": "tu-correo@gmail.com",
  "SenderPassword": "xxxxxxxxxxxxxxxx"
}
```

`SenderPassword` **no es tu contraseña normal de Gmail**: es una "contraseña de
aplicación" de 16 caracteres, generada en
[myaccount.google.com/apppasswords](https://myaccount.google.com/apppasswords)
(requiere tener la verificación en dos pasos activada en la cuenta). Si usas otro
proveedor SMTP, ajusta también `Host`/`Port`/`EnableSsl` en esa misma sección.

Si no configuras estos valores, el bloqueo de la cuenta funciona igual — el envío
de correo simplemente falla en silencio (no afecta el flujo de login).

## Usuarios de prueba

| Usuario     | Contraseña     | Escenario                                    |
|-------------|----------------|----------------------------------------------|
| `admin`     | `Admin123`     | Cuenta activa → ingreso directo al perfil    |
| `nuevo`     | `Nuevo123`     | Cuenta pendiente → pantalla de activación    |
| `bloqueado` | `Bloqueado123` | Cuenta bloqueada → pantalla de bloqueo       |

## Flujo de la aplicación

1. **Login** (`/Account/Login`): valida las credenciales.
   - Credenciales inválidas → mensaje de error e intentos restantes.
   - Al **5.º intento fallido** → la cuenta se bloquea (pantalla *Cuenta bloqueada*) y se
     intenta notificar por correo al usuario (ver sección de correo, más abajo).
2. **Activación** (`/Account/Activate`): cuentas nuevas deben activarse antes de ingresar.
3. **Perfil** (`/Profile`): muestra los datos del usuario autenticado.
   - Aviso de **expiración de sesión** por inactividad (20 min) con opción de extenderla.
   - La sesión se maneja con una cookie de autenticación firmada (un token real, no un
     simple flag) con expiración deslizante: cualquier actividad real del usuario
     (clics, teclas, scroll) le hace un ping liviano al servidor como máximo una vez por
     minuto, renovando el token. Solo si pasan 20 minutos **sin ninguna actividad real**
     el token expira y la sesión se cierra.

### Interacciones del lado del cliente (JavaScript)

- Mostrar/ocultar contraseña.
- Selector de tipo de documento **DNI / CE**.
- Botón *Ingresar* que se activa (azul sólido) al completar ambos campos.
- Validación de campos obligatorios antes de enviar.
- Aviso de expiración de sesión con cuenta regresiva.

## Base de datos

- Tabla: **`usuarios`**
- Convención de columnas: **minúsculas con `snake_case`**
  (`nombre_usuario`, `apellido_paterno`, `correo_institucional`, etc.).
- Las contraseñas se almacenan como **hash SHA-256 (Base64)**, nunca en texto plano.

Para reiniciar la base de datos y probar el flujo desde cero: elimínala, vuelve
a ejecutar la app (recrea la tabla vacía) y corre el script de nuevo.

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "DROP DATABASE IF EXISTS gestion_usuarios;"
dotnet run --project GestionUsuarios.Web
# Detén la app (Ctrl+C) y luego:
sqlcmd -S "(localdb)\MSSQLLocalDB" -i "GestionUsuarios.Infrastructure\Scripts\InitDatabase.sql"
```
