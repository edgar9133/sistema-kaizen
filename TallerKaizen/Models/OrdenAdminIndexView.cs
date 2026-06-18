using TallerKaizen.Filtros;

namespace TallerKaizen.Models
{
    public class OrdenAdminIndexView
    {
        public FiltroOrden Filtro { get; set; } = new FiltroOrden();
        public IEnumerable<OrdenAdminView> Ordenes { get; set; }
    }
}
