using System.ComponentModel.DataAnnotations;

namespace ArchiSpace3D.Api.Dtos
{
    public class CrearProyectoRequest
    {
        public int? Idarquitecto { get; set; }
        public int? Idcliente { get; set; }

        [Required(ErrorMessage = "El nombre del proyecto es obligatorio.")]
        [StringLength(255)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Descripcion { get; set; }

        [StringLength(255)]
        public string? Ubicacion { get; set; }

        [StringLength(50)]
        public string? Estado { get; set; }

        [Range(0, 999999999999.99)]
        public decimal? Presupuesto { get; set; }

        [StringLength(20)]
        public string? Codigosalaactiva { get; set; }
    }

    public class ActualizarProyectoRequest
    {
        [Required]
        public int Idproyecto { get; set; }

        public int? Idcliente { get; set; }

        [Required(ErrorMessage = "El nombre del proyecto es obligatorio.")]
        [StringLength(255)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Descripcion { get; set; }

        [StringLength(255)]
        public string? Ubicacion { get; set; }

        [StringLength(50)]
        public string? Estado { get; set; }

        [Range(0, 999999999999.99)]
        public decimal? Presupuesto { get; set; }

        [StringLength(1024)]
        public string? Imagenurl { get; set; }
    }
}
