using System.ComponentModel.DataAnnotations;

namespace ArchiSpace3D.Api.Dtos
{
    public class CrearEspacioFisicoRequest
    {
        [Range(1, int.MaxValue)]
        public int Idproyecto { get; set; }

        [StringLength(1000)]
        public string? Descripcion { get; set; }

        public decimal? Anchoaproximado { get; set; }
        public decimal? Largoaproximado { get; set; }
        public decimal? Altoaproximado { get; set; }
        public string? Puntosreferencia { get; set; }
        public decimal? Orientacionazimuth { get; set; }
        public DateTime? Fechacaptura { get; set; }
    }

    public class ActualizarEspacioFisicoRequest
    {
        [Required]
        public int Idespaciofisico { get; set; }

        public int Idproyecto { get; set; }

        [StringLength(1000)]
        public string? Descripcion { get; set; }

        public decimal? Anchoaproximado { get; set; }
        public decimal? Largoaproximado { get; set; }
        public decimal? Altoaproximado { get; set; }
        public string? Puntosreferencia { get; set; }
        public decimal? Orientacionazimuth { get; set; }
        public DateTime? Fechacaptura { get; set; }
    }

    public class CrearVersionDisenoRequest
    {
        [Range(1, int.MaxValue)]
        public int Idproyecto { get; set; }

        [Range(1, int.MaxValue)]
        public int Numeroversion { get; set; }

        public bool? Esactual { get; set; }
        public DateTime? Fechacreacion { get; set; }
        public string? Puntosreferencia { get; set; }
    }

    public class ActualizarVersionDisenoRequest
    {
        [Required]
        public int Idversiondiseno { get; set; }

        public int Idproyecto { get; set; }
        public int Numeroversion { get; set; }
        public bool? Esactual { get; set; }
        public string? Puntosreferencia { get; set; }
    }

    public class MarcarActualRequest
    {
        [Range(1, int.MaxValue)]
        public int IdProyecto { get; set; }
    }

    public class CrearElementoEstructuralRequest
    {
        [Range(1, int.MaxValue)]
        public int Idversiondiseno { get; set; }

        [Required]
        [StringLength(50)]
        public string Tipo { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Material { get; set; }

        public decimal? Posicionx { get; set; }
        public decimal? Posiciony { get; set; }
        public decimal? Posicionz { get; set; }
        public decimal? Dimensionancho { get; set; }
        public decimal? Dimensionalto { get; set; }
        public decimal? Dimensionprofundidad { get; set; }
    }

    public class ActualizarElementoEstructuralRequest
    {
        [Required]
        public int Idelementoestructural { get; set; }

        [Range(1, int.MaxValue)]
        public int Idversiondiseno { get; set; }

        [Required]
        [StringLength(50)]
        public string Tipo { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Material { get; set; }

        public decimal? Posicionx { get; set; }
        public decimal? Posiciony { get; set; }
        public decimal? Posicionz { get; set; }
        public decimal? Dimensionancho { get; set; }
        public decimal? Dimensionalto { get; set; }
        public decimal? Dimensionprofundidad { get; set; }
    }

    public class CrearModeloImportadoRequest
    {
        [Range(1, int.MaxValue)]
        public int Idversiondiseno { get; set; }

        [Required]
        [StringLength(255)]
        public string Nombrearchivo { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Formato { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Rutastorage { get; set; } = string.Empty;

        public decimal? Posicionx { get; set; }
        public decimal? Posiciony { get; set; }
        public decimal? Posicionz { get; set; }
        public decimal? Rotacionx { get; set; }
        public decimal? Rotaciony { get; set; }
        public decimal? Rotacionz { get; set; }
        public decimal? Escalax { get; set; }
        public decimal? Escalay { get; set; }
        public decimal? Escalaz { get; set; }
    }

    public class ActualizarTransformModeloRequest
    {
        [Required]
        public int Idmodeloimportado { get; set; }

        [Range(1, int.MaxValue)]
        public int Idversiondiseno { get; set; }

        public decimal? Posicionx { get; set; }
        public decimal? Posiciony { get; set; }
        public decimal? Posicionz { get; set; }
        public decimal? Rotacionx { get; set; }
        public decimal? Rotaciony { get; set; }
        public decimal? Rotacionz { get; set; }
        public decimal? Escalax { get; set; }
        public decimal? Escalay { get; set; }
        public decimal? Escalaz { get; set; }
    }
}
