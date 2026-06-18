using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TallerKaizen.Models
{
    public class OrdenResponsableView
    {
        public OrdenUsuarioViewPreview ordenUsuarioViewPreview {  get; set; } = new();
        public OrdenResponsable ordenResponsable { get; set; } = new();

        [Display(Name = "Fecha estimada de entrega")]

        public DateTime FechaEstimaEntrega {  get; set; }

    }
}
