namespace TallerKaizen.Models
{
    public class ResumenView
    {
        public string UserName {  get; set; }
        public float HorasOrdenes { get; set; }
        public float HorasPlaneacion { get; set; }
    }

    public class ResumenView2
    {
        public string UserName { get; set; }
        public float HorasTrabajadas { get; set; }
        public float CantidadOrdenes { get; set; }
    }
}
