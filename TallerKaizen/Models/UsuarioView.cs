using Microsoft.AspNetCore.Mvc.Rendering;

namespace TallerKaizen.Models
{
    public class UsuarioView
    {
        public UsuarioForm Usuario { get; set; }
        public IEnumerable<SelectListItem>? Departamentos { get; set; }
        public IEnumerable<SelectListItem>? Roles { get; set; }
        public IEnumerable<Departamento>? DepartamentosGuardados { get; set; }

    }
}
