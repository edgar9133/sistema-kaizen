using TallerKaizen.Filtros;

namespace TallerKaizen.Models
{
    public class OrdenUsuarioIndexView
    {
        public FiltroOrden Filtro { get; set; } = new FiltroOrden();
        public IEnumerable<OrdenUsuarioView> Ordenes { get; set; }
    }
}
