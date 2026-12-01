using ArchiSpace3D.Api.Dtos;
using ArchiSpace3D.Api.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ArchiSpace3D.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                var (token, usuario) = await _authService.LoginAsync(request.Email, request.ObtenerClave());

                return Ok(new LoginResponse
                {
                    Token = token,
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
                });
            }
            catch (InvalidOperationException ex)
            {
                return Unauthorized(ex.Message);
            }
        }
    }
}
