using System.ComponentModel.DataAnnotations;

namespace TallerKaizen.Models
{
    public class OrdenResponsable
    {
        [Display(Name = "Orden de trabajo")]

        public int IdOrden { get; set; }
        [Required(ErrorMessage = "Ingrese seguridad")]
        public bool? Seguridad { get; set; }
        [Required(ErrorMessage = "Ingrese calidad")]
        public int Calidad { get; set; }
        [Required(ErrorMessage = "Ingrese entrega")]
        public int Entrega { get; set; }
        [Required(ErrorMessage = "Ingrese costo")]
        public int Costo { get; set; }
        public int Prioridad => Calidad + Entrega + Costo;
        [Display(Name = "Entrega material")]
        [Required(ErrorMessage = "Seleccione entrega de material")]
        public bool? EntregaMaterial { get; set; }
        [Display(Name = "Costo de fabricación")]
        [Required(ErrorMessage = "Ingrese costo de fabricacion")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Ingrese un número válido")]
        public decimal CostoFabricacion { get; set; }
        [Display(Name = "Costo de proveedor")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Ingrese un costo válido")]
        public decimal CostoProveedor { get; set; }
        public decimal Diferencia => CostoProveedor - CostoFabricacion; 
        [Required(ErrorMessage = "Ingresa horas hombre")]
        [Display(Name = "Horas hombre")]

        [Range(0.01, double.MaxValue, ErrorMessage = "Ingrese un valor válido")]
        public float HorasHombre { get; set; }
        [StringLength(maximumLength: 200, ErrorMessage = "La descripción supera el limite de carácteres")]
        [Required(ErrorMessage = "Ingresa observaciones")]
        public string Observaciones { get; set; }
        public int? EstatusNivel {  get; set; }
        public DateTime? FechaEstimaEntrega {  get; set; }
    }

}
