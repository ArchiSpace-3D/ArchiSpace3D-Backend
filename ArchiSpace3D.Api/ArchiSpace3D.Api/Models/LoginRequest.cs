namespace ArchiSpace3D.Api.Models
{
    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string? Contrasena { get; set; }
        public string? Password { get; set; }

        public string ObtenerClave() => !string.IsNullOrEmpty(Contrasena) ? Contrasena : (Password ?? string.Empty);
    }
}
