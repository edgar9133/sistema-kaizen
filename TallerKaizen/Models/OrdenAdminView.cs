using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.ComponentModel.DataAnnotations;
using TallerKaizen.Filtros;

namespace TallerKaizen.Models
{
    public class OrdenAdminView
    {
        public string IdUsuario { get; set; }
        public int IdOrden { get; set; }
        public string Titulo { get; set; }
        [Display(Name = "Tipo de requerimiento")]
        public string TipoRequerimiento { get; set; }
        [Display(Name = "Fecha de registro")]
        public DateTime FechaAlta { get; set; }
        [Display(Name = "Fecha requerida")]
        public DateTime FechaRequerida { get; set; }
        public string Nivel3 { get; set; }
        public string Usuario { get; set; }
        [Display(Name = "Horas hombre")]
        public float HorasHombre { get; set; }
        public string Responsable { get; set; }
        [Display(Name = "Fecha estimada de entrega")]
        public DateTime FechaEstimaEntrega { get; set; }
        [Display(Name = "Fecha real de entrega")]
        public DateTime FechaRealEntrega { get; set; }
        public string Estatus { get; set; }
        public string? Codigo { get; set; }
        public decimal? HorasTrabajadas { get; set; }
        public bool? TienePendientes { get; set; } 
        public int? EstatusNivel {  get; set; }
    }
}
