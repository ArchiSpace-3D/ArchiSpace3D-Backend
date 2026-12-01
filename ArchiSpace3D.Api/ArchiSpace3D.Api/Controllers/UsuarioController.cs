using ArchiSpace3D.Api.Dtos;
using ArchiSpace3D.Api.Models;
using ArchiSpace3D.Api.Service;
using ArchiSpace3D.Api.Util;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ArchiSpace3D.Api.Controllers
{
    [Route("api/[controller]")]
    public class UsuarioController : ArchiControllerBase
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IProyectoService _proyectoService;
        private readonly JwtTokenGenerator _jwtGenerator;
        private readonly ISupabaseStorageService _storageService;

        public UsuarioController(
            IUsuarioService usuarioService,
            IProyectoService proyectoService,
            JwtTokenGenerator jwtGenerator,
            ISupabaseStorageService storageService)
        {
            _usuarioService = usuarioService;
            _proyectoService = proyectoService;
            _jwtGenerator = jwtGenerator;
            _storageService = storageService;
        }

        private static Usuario SanitizarUsuario(Usuario u)
        {
            u.Contrasena = string.Empty;
            u.Tokenrecuperacion = null;
            u.Fcmtoken = null;
            return u;
        }

        private LoginResponse ConstruirLoginResponse(Usuario usuario) => new()
        {
            Token = _jwtGenerator.GenerarToken(usuario),
            Idusuario = usuario.Idusuario,
            Nombre = usuario.Nombre,
            Apellido = usuario.Apellido,
            Email = usuario.Email,
            Rol = usuario.Rol,
            Telefono = usuario.Telefono,
            Direccion = usuario.Direccion,
            Tipodocumento = usuario.Tipodocumento,
            Numerodocumento = usuario.Numerodocumento,
            Avatarurl = usuario.Avatarurl
        };

        private async Task<HashSet<int>> ObtenerIdsPermitidosClienteAsync()
        {
            var proyectos = await _proyectoService.GetByClienteAsync(IdUsuarioActual);
            var ids = proyectos
                .Where(p => p.Idarquitecto.HasValue && p.Idarquitecto.Value > 0)
                .Select(p => p.Idarquitecto!.Value)
                .ToHashSet();
            ids.Add(IdUsuarioActual);
            return ids;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var usuarios = await _usuarioService.GetAllAsync();

            if (!EsArquitecto)
            {
                var permitidos = await ObtenerIdsPermitidosClienteAsync();
                usuarios = usuarios.Where(u => permitidos.Contains(u.Idusuario));
            }

            return Ok(usuarios.Select(SanitizarUsuario));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (!EsArquitecto && id != IdUsuarioActual)
            {
                var permitidos = await ObtenerIdsPermitidosClienteAsync();
                if (!permitidos.Contains(id))
                    return Forbid();
            }

            var usuario = await _usuarioService.GetByIdAsync(id);
            return usuario is null ? NotFound() : Ok(SanitizarUsuario(usuario));
        }

        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        [HttpPost]
        public async Task<IActionResult> Registrar([FromBody] RegistrarUsuarioRequest dto)
        {
            var usuario = new Usuario
            {
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Email = dto.Email,
                Contrasena = dto.Contrasena,
                Rol = dto.Rol,
                Telefono = dto.Telefono,
                Direccion = dto.Direccion,
                Tipodocumento = dto.Tipodocumento,
                Numerodocumento = dto.Numerodocumento,
                Avatarurl = dto.Avatarurl
            };

            try
            {
                var creado = await _usuarioService.RegistrarAsync(usuario);
                return CreatedAtAction(nameof(GetById), new { id = creado.Idusuario }, SanitizarUsuario(creado));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var usuario = await _usuarioService.LoginAsync(request.Email, request.ObtenerClave());
            if (usuario == null)
                return Unauthorized("Credenciales inválidas o cuenta inactiva.");

            return Ok(ConstruirLoginResponse(usuario));
        }

        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        [HttpPost("google-login")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginRequest request)
        {
            var googleEmail = await _usuarioService.ValidarTokenSupabaseAsync(request.AccessToken);
            if (googleEmail == null)
                return Unauthorized("Token de Google inválido o expirado.");

            try
            {
                var usuario = await _usuarioService.LoginOrRegistrarGoogleAsync(googleEmail);
                return Ok(ConstruirLoginResponse(usuario));
            }
            catch (InvalidOperationException ex)
            {
                return Unauthorized(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarUsuarioDto dto)
        {
            if (id != dto.Idusuario)
                return BadRequest("El id de la URL no coincide con el del body.");

            if (IdUsuarioActual != id && !EsArquitecto)
                return Forbid();

            try
            {
                var actualizado = await _usuarioService.ActualizarPerfilAsync(dto);
                return actualizado ? NoContent() : NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [HttpPost("{id}/avatar")]
        public async Task<IActionResult> UploadAvatar(int id, IFormFile file)
        {
            if (IdUsuarioActual != id && !EsArquitecto)
                return Forbid();

            if (file == null || file.Length == 0)
                return BadRequest("No se proporcionó ningún archivo.");

            var user = await _usuarioService.GetByIdAsync(id);
            if (user == null)
                return NotFound("El usuario no existe.");

            var (success, urlOrError) = await _storageService.SubirImagenAsync("avatars", "avatar", id, file);
            if (!success)
                return BadRequest(urlOrError);

            user.Avatarurl = urlOrError;
            await _usuarioService.ActualizarAsync(user);

            return Ok(new { url = urlOrError });
        }

        [HttpPost("{id}/fcm-token")]
        public async Task<IActionResult> ActualizarFcmToken(int id, [FromBody] ActualizarFcmTokenDto dto)
        {
            if (IdUsuarioActual != id)
                return Forbid();

            if (id != dto.Idusuario)
                return BadRequest("El id de la URL no coincide con el del body.");

            if (string.IsNullOrWhiteSpace(dto.Token))
                return BadRequest("El token no puede estar vacío.");

            var actualizado = await _usuarioService.ActualizarFcmTokenAsync(id, dto.Token);
            return actualizado ? NoContent() : NotFound();
        }

        [Authorize(Roles = "Arquitecto")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            if (id == IdUsuarioActual)
                return BadRequest("No puedes eliminar tu propia cuenta.");

            var objetivo = await _usuarioService.GetByIdAsync(id);
            if (objetivo is null) return NotFound();
            if (string.Equals(objetivo.Rol, "Arquitecto", StringComparison.OrdinalIgnoreCase))
                return Forbid();

            var eliminado = await _usuarioService.EliminarAsync(id);
            return eliminado ? NoContent() : NotFound();
        }
    }
}
