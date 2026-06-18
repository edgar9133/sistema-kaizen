using Microsoft.AspNetCore.Mvc.Rendering;

namespace TallerKaizen.Models
{
    public class DepartamentoView
    {
        public Departamento? Departamento { get; set; }
        public IEnumerable <SelectListItem>? Estatus { get; set; }
        public string? EstatusSeleccionado { get; set; }
    }
}
