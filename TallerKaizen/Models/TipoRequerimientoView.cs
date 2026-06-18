using Microsoft.AspNetCore.Mvc.Rendering;

namespace TallerKaizen.Models
{
    public class TipoRequerimientoView
    {
        public TipoRequerimiento? TipoRequerimiento { get; set; }
        public IEnumerable <SelectListItem>? Estatus { get; set; }
        public string? EstatusSeleccionado {  get; set; }
    }
}
