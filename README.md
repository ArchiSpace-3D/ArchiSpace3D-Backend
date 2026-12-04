# ArchiSpace3D Backend (`ArchiSpace3D.Api`)

![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square&logo=dotnet)
![ASP.NET Core](https://img.shields.io/badge/API-ASP.NET%20Core-512BD4?style=flat-square)
![PostgreSQL](https://img.shields.io/badge/Database-Supabase%20PostgreSQL-3ECF8E?style=flat-square&logo=supabase&logoColor=white)
![SignalR](https://img.shields.io/badge/Realtime-SignalR-007AFF?style=flat-square)
![Firebase](https://img.shields.io/badge/Push-Firebase%20FCM-FFCA28?style=flat-square&logo=firebase&logoColor=black)
![Railway](https://img.shields.io/badge/Deploy-Railway-0B0D0E?style=flat-square&logo=railway)

API REST y servidor de colaboración en tiempo real para **ArchiSpace3D**, construido en **ASP.NET Core (.NET 10)** con persistencia en **PostgreSQL (Supabase)**, salas en vivo con **SignalR** y notificaciones push nativas mediante **Firebase Admin SDK**.

> **Producción:** `https://archispace3d-backend-production.up.railway.app`  
> **Repositorio del Frontend:** [ArchiSpace-3D/ArchiSpace3D-Frontend](https://github.com/ArchiSpace-3D/ArchiSpace3D-Frontend)

---

## Tecnologías y Arquitectura

- **Runtime y Framework:** ASP.NET Core **(.NET 10)** con arquitectura por capas (`Controllers` → `Service` → `Dao` → `Data/EF Core`).
- **Base de Datos:** PostgreSQL en **Supabase** + **Entity Framework Core 10** (`Npgsql`), columnas `jsonb` para planos CAD y migración automática idempotente en arranque (`DatabaseInitializer`).
- **Seguridad:** Autenticación **JWT Bearer**, hashing de contraseñas con **BCrypt**, **Google OAuth** vía Supabase, validación de pertenencia por proyecto/rol en `ArchiControllerBase`, **Rate Limiting** en endpoints de autenticación y manejo centralizado de errores (`GlobalExceptionMiddleware`).
- **Tiempo Real y Push:** Hub **SignalR** (`/hubs/sala`) con validación de membresía + **Firebase Cloud Messaging** configurado con prioridad alta para Android (`archispace_alerts_high`) y APNs para iOS.
- **Almacenamiento Multimedia:** Subida de avatares, portadas de proyectos y fotografías de sugerencias a **Supabase Storage**.

---

## Estructura del Proyecto

```text
ArchiSpace3D.Api/ArchiSpace3D.Api/
├── Controllers/       # Endpoints REST y clase base ArchiControllerBase con control de acceso
├── Dao/               # Acceso a datos con EF Core (I*Dao / *Dao) y operaciones transaccionales
├── Data/              # ArchiSpaceContext (mapeo de entidades y relaciones PostgreSQL)
├── Dtos/              # Contratos de entrada y salida validados con DataAnnotations
├── Extensions/        # Registro modular de persistencia, servicios, auth, rate limiting y Swagger
├── Hubs/              # SalaColaborativaHub (/hubs/sala) para eventos SignalR en vivo
├── Middleware/        # GlobalExceptionMiddleware (respuestas JSON uniformes + TraceId)
├── Models/            # Entidades de dominio mapeadas a Supabase
├── Service/           # Reglas de negocio (I*Service / *Service), Push FCM y Supabase Storage
└── Util/              # JwtTokenGenerator, FirebaseInitializer y DatabaseInitializer
```

---

## Endpoints Principales

| Recurso | Rutas clave | Descripción |
| :--- | :--- | :--- |
| **Autenticación y Usuarios** | `POST /api/usuario`, `POST /api/usuario/login`, `POST /api/usuario/google-login`, `POST /api/usuario/{id}/fcm-token`, `POST /api/usuario/{id}/avatar` | Registro, inicio de sesión (credenciales o Google), perfil, avatar y token push FCM. |
| **Proyectos y Planos CAD** | `GET /api/proyecto/resumen`, `POST /api/proyecto`, `POST /api/proyecto/{id}/plano`, `POST /api/proyecto/{id}/activar-sala`, `DELETE /api/proyecto/{id}` | Portafolio con conteos agregados, guardado atómico de planos CAD (`jsonb`), apertura de sala y borrado transaccional completo. |
| **Versiones de Diseño** | `GET /api/versionDiseno/proyecto/{id}`, `GET /api/versionDiseno/proyecto/{id}/actual`, `PUT /api/versionDiseno/{id}/actual` | Historial de versiones del plano y cambio de versión activa. |
| **Espacios Físicos** | `GET /api/espacioFisico/proyecto/{id}`, `GET /api/espacioFisico/proyecto/{id}/lista`, `POST /api/espacioFisico` | Múltiples espacios físicos por proyecto aislados del registro técnico `__PLANO_CAD__`. |
| **Mediciones** | `GET /api/Medicion/proyecto/{id}`, `POST /api/Medicion`, `DELETE /api/Medicion/{id}` | Registro de mediciones AR, CAD 2D y cómputos técnicos. |
| **Sugerencias** | `GET /api/Sugerencia/proyecto/{id}`, `POST /api/Sugerencia`, `POST /api/Sugerencia/{id}/imagen`, `PUT /api/Sugerencia/{id}/estado` | Solicitudes geolocalizadas del cliente con foto opcional y flujo de aprobación del arquitecto. |
| **Invitaciones** | `POST /api/invitacion`, `PUT /api/invitacion/codigo/{codigo}/usar` | Vinculación de clientes a proyectos mediante código de sala. |
| **Notificaciones y Tiempo Real** | `GET /api/notificacion/mis-notificaciones`, `PUT /api/notificacion/{id}/leer`, `PUT /api/notificacion/leer-todas`, `WS /hubs/sala` | Bandeja unificada, lectura en lote y entrega en tiempo real por SignalR + Push FCM. |

---

## Configuración y Ejecución Local

1. **Clonar el repositorio:**
   ```bash
   git clone https://github.com/ArchiSpace-3D/ArchiSpace3D-Backend.git
   cd ArchiSpace3D-Backend
   ```

2. **Variables de entorno recomendadas (producción / Railway):**
   - `ConnectionStrings__DefaultConnection` — Cadena de conexión PostgreSQL (Supabase).
   - `Jwt__Key` — Clave secreta para firma de tokens JWT.
   - `Supabase__Url` y `Supabase__AnonKey` — Credenciales para validación OAuth y Storage.
   - `FIREBASE_CREDENTIALS_JSON` *(opcional en local)* — JSON de cuenta de servicio de Firebase para envío real de notificaciones Push.
   - `EnableSwagger=true` *(opcional)* — Habilita la interfaz Swagger fuera de `Development`.

3. **Compilar y ejecutar:**
   ```bash
   dotnet run --project ArchiSpace3D.Api/ArchiSpace3D.Api/ArchiSpace3D.Api.csproj
   ```

4. **Documentación interactiva (Swagger):**
   - Al ejecutar en modo `Development`, abre `http://localhost:<puerto>/swagger` o verifica el estado en `GET /`.

---

## Ramas del Repositorio

- `main`: Rama principal sincronizada con producción.
- `Angel` / `Karen`: Ramas activas de desarrollo y despliegue colaborativo.
