namespace TallerKaizen.Models
{
    public class Orden
    {
        public int Id { get; set; }
        public DateTime Name { get; set; }
        public OrdenResponsable ordenResponsable { get; set; }
        public OrdenUsuario ordenUsuario { get; set; }
        public string Estatus { get; set; }
    }
}
