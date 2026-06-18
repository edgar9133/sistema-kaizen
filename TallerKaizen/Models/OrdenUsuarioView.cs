using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using TallerKaizen.Filtros;

namespace TallerKaizen.Models
{
    public class OrdenUsuarioView : OrdenUsuario
    {
        public string? UserName { get; set; }
        public IEnumerable<SelectListItem>? Departamentos { get; set; }
        public IEnumerable<SelectListItem>? Nivel1 { get; set; }
        [Display(Name = "Proceso")]
        public string? IdNivel1 { get; set; }
        public IEnumerable<SelectListItem>? Nivel2 { get; set; }
        [Display(Name = "Área")]
        public string? IdNivel2 { get; set; }
        public IEnumerable<SelectListItem>? Nivel3 { get; set; }
        [Display(Name = "Sub área")]
        public string? IdNivel3 { get; set; }
        public IEnumerable<SelectListItem>? AreasTaller { get; set; }
        [Display(Name = "Área taller")]
        public int? IdAreaTaller {  get; set; }
        public IEnumerable<SelectListItem>? TipoRequerimiento { get; set; }
        [Display(Name = "Tipo de requerimiento")]
        public string? TipoRequerimientoS { get; set; }
        [MinLength(1, ErrorMessage = "Ingresa el área")]
        [AreasRepetidas(ErrorMessage = "Areas duplicadas")]
        public List<int> Areas { get; set; } = new List<int>();
        [Display(Name = "Orden de trabajo")]
        public string? Nomenclatura { get; set; }
        [Display(Name = "Sub área")]
        public string? Nivel3S { get; set; }
        public IFormFile? Imagen1 { get; set; }
        public IFormFile? Imagen2 { get; set; }
        public IFormFile? Imagen3 { get; set; }
        public List<Imagen> Imagenes { get; set; } = new();
        public IEnumerable<Area>? AreasGuardadas { get; set; } 
        public string? Estatus { get; set; }
        [Display(Name = "Orden de trabajo")]
        public string? Codigo { get; set;}
        public FiltroOrden Filtro { get; set; } = new FiltroOrden();
        public string? Observaciones { get; set; }
        public decimal? Porcentaje { get; set; }


    }

    public class AreasRepetidas: ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            var areas = value as List<int>;

            if (areas == null|| areas.Count ==0) return true;

            return areas.Count == areas.Distinct().Count();
        }
    }
}
