using Microsoft.AspNetCore.Mvc.Rendering;

namespace TallerKaizen.Models
{
    public class AreaView
    {
        public Area Area { get; set; }
        public IEnumerable<SelectListItem>? Estatus { get; set; }
        public string? EstatusSeleccionado { get; set; } 
    }
}
