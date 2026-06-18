using System.ComponentModel.DataAnnotations;

namespace TallerKaizen.Models
{
    public class OrdenUsuarioViewPreview
    {
        [Display(Name = "Orden de trabajo")]
        public string? Codigo { get; set; }
        [Display(Name = "Sub área")]
        public string? Nivel3S { get; set; }
        public DateTime FechaAlta { get; set; }
        [StringLength(maximumLength: 50, ErrorMessage = "No puede ser mayor a {1} caracteres")]
        public string? Motivo { get; set; }
        [Display(Name = "Tipo de requerimiento")]
        public string? TipoRequerimientoS { get; set; }

        [Display(Name = "Fecha requerida")]

        public string? FechaRequerida { get; set; }

        public string? IdUsuario { get; set; }
        public string? UserName { get; set; }
        public int IdAreaTaller { get; set; }
        public int IdTipoRequerimiento { get; set; }
        public string? Titulo { get; set; }

        [StringLength(maximumLength: 250, ErrorMessage = "La descripción supera el limite de carácteres")]
        public string? Descripcion { get; set; }
        public List<Imagen> Imagenes { get; set; } = new();
        public IEnumerable<Area>? AreasGuardadas { get; set; }
        public int? EstatusNivel { get; set; }
    }
}
