using ArchiSpace3D.Api.Models;
using ArchiSpace3D.Api.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiSpace3D.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthServiceImpl _authService;

        public AuthController(AuthServiceImpl authService)
        {
            _authService = authService;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                var (token, usuario) = await _authService.LoginAsync(request.Email, request.ObtenerClave());

                return Ok(new
                {
                    token,
                    usuario.Idusuario,
                    usuario.Nombre,
                    usuario.Apellido,
                    usuario.Email,
                    usuario.Telefono,
                    usuario.Direccion,
                    usuario.Tipodocumento,
                    usuario.Numerodocumento,
                    usuario.Avatarurl,
                    usuario.Rol
                });
            }
            catch (InvalidOperationException ex)
            {
                return Unauthorized(ex.Message);
            }
        }
    }
}
