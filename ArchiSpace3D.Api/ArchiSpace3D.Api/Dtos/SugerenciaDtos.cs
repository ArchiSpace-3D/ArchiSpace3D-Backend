using System.ComponentModel.DataAnnotations;

namespace ArchiSpace3D.Api.Dtos
{
    public class CrearSugerenciaRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "El proyecto es obligatorio.")]
        public int Idproyecto { get; set; }

        public int Idusuario { get; set; }

        [Required(ErrorMessage = "El título de la sugerencia es obligatorio.")]
        [StringLength(255)]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción de la sugerencia es obligatoria.")]
        [StringLength(4000)]
        public string Descripcion { get; set; } = string.Empty;
    }
}
