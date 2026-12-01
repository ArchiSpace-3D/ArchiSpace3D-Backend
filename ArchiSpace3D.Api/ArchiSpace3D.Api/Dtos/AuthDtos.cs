using System.ComponentModel.DataAnnotations;

namespace ArchiSpace3D.Api.Dtos
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "El email es obligatorio.")]
        [EmailAddress(ErrorMessage = "El formato del email no es válido.")]
        public string Email { get; set; } = string.Empty;

        public string? Contrasena { get; set; }
        public string? Password { get; set; }

        public string ObtenerClave() =>
            !string.IsNullOrEmpty(Contrasena) ? Contrasena : (Password ?? string.Empty);
    }

    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public int Idusuario { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }
        public string? Tipodocumento { get; set; }
        public string? Numerodocumento { get; set; }
        public string? Avatarurl { get; set; }
    }

    public class GoogleLoginRequest
    {
        [Required(ErrorMessage = "El token de acceso es obligatorio.")]
        public string AccessToken { get; set; } = string.Empty;
    }

    public class RegistrarUsuarioRequest
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(100)]
        public string Apellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email es obligatorio.")]
        [EmailAddress(ErrorMessage = "El formato del email no es válido.")]
        [StringLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [StringLength(255, MinimumLength = 6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
        public string Contrasena { get; set; } = string.Empty;

        [StringLength(20)]
        public string Rol { get; set; } = "Cliente";

        [StringLength(20)]
        public string? Telefono { get; set; }

        [StringLength(255)]
        public string? Direccion { get; set; }

        [StringLength(50)]
        public string? Tipodocumento { get; set; }

        [StringLength(50)]
        public string? Numerodocumento { get; set; }

        [StringLength(1024)]
        public string? Avatarurl { get; set; }
    }

    public class ActualizarUsuarioDto
    {
        [Required]
        public int Idusuario { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Apellido { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Telefono { get; set; }

        [StringLength(255)]
        public string? Direccion { get; set; }

        [StringLength(50)]
        public string? Tipodocumento { get; set; }

        [StringLength(50)]
        public string? Numerodocumento { get; set; }

        [StringLength(1024)]
        public string? Avatarurl { get; set; }

        [StringLength(255)]
        public string? Contrasena { get; set; }

        public bool? Activo { get; set; }
    }

    public class ActualizarFcmTokenDto
    {
        [Required]
        public int Idusuario { get; set; }

        [Required(ErrorMessage = "El token FCM es obligatorio.")]
        [StringLength(512)]
        public string Token { get; set; } = string.Empty;
    }
}
