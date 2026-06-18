namespace TallerKaizen.Models
{
    public class OrdenAsignarView
    {
        public IEnumerable<UsuarioTallerAsignar> UsuariosTaller { get; set; }

        public int IdOrden { get; set; }
        public string Codigo { get; set; }
    }
}
