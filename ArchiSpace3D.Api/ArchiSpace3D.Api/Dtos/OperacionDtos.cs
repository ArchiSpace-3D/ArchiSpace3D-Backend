using System.ComponentModel.DataAnnotations;

namespace ArchiSpace3D.Api.Dtos
{
    public class CrearInvitacionRequest
    {
        [Range(1, int.MaxValue)]
        public int Idproyecto { get; set; }

        public int Idarquitecto { get; set; }

        [Required(ErrorMessage = "El código de invitación es obligatorio.")]
        [StringLength(50, MinimumLength = 3)]
        public string Codigo { get; set; } = string.Empty;

        public DateTime? Fechaexpiracion { get; set; }
    }

    public class UsarInvitacionRequest
    {
        public int IdClienteUsado { get; set; }
    }

    public class CrearMedicionRequest
    {
        [Range(1, int.MaxValue)]
        public int Idproyecto { get; set; }

        public string? Puntoinicial { get; set; }
        public string? Puntofinal { get; set; }

        [Range(0, 1000000)]
        public decimal Distancia { get; set; }

        public DateTime? Fechamedicion { get; set; }

        [StringLength(120)]
        public string? Etapa { get; set; }

        [StringLength(120)]
        public string? Partida { get; set; }

        [StringLength(500)]
        public string? Descripcion { get; set; }

        public int? Veces { get; set; }
        public decimal? Largo { get; set; }
        public decimal? Ancho { get; set; }
        public decimal? Alto { get; set; }

        [StringLength(30)]
        public string? Unidad { get; set; }

        public decimal? Totalparcial { get; set; }
    }

    public class CrearNotificacionRequest
    {
        [Range(1, int.MaxValue)]
        public int Idproyecto { get; set; }

        public int? Idversiondiseno { get; set; }

        [StringLength(50)]
        public string? Tipo { get; set; }

        [Required(ErrorMessage = "El mensaje de notificación es obligatorio.")]
        [StringLength(1000)]
        public string Mensaje { get; set; } = string.Empty;
    }
}
