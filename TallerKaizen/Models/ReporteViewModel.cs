using System.ComponentModel.DataAnnotations;

namespace TallerKaizen.Models
{
    public class ReporteViewModel
    {
        public FechasRequest Fechas { get; set; }
        public IEnumerable<ReporteDto> Datos { get; set; }
    }

    public class FechasRequest
    {
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
    }

    public class ReporteDto
    {
        public int IdOrden { get; set; }
        public string Codigo {  get; set; }
        public string Titulo { get; set; }
        public string Departamento { get; set; }
        public string Area { get; set; }
        [Display(Name = "Solicitud")]
        public DateTime FechaSolicitud  { get; set; }
        [Display(Name = "Inicio actividad")]
        public DateTime FechaInicioActividad { get; set; }
        [Display(Name = "Fin actividad")]
        public DateTime FechaFinActividad { get; set; }
        public string Estatus { get; set; }
        public int NivelEstatus { get; set; }
        public DateTime FechaCambio { get; set; }
        public int Seguridad { get; set; }
        public int Calidad { get; set; }
        public int Entrega { get; set; }
        public int Costo { get; set;}
        public int Prioridad { get; set; }
        [Display(Name = "Usuario")]
        public string Solicitante { get; set; }
        [Display(Name = "Responsable")]
        public string Responsable { get; set; }
        [Display(Name = "Horas hombre")]
        public float HorasHombre { get; set; }
        [Display(Name = "Horas de trabajo")]
        public float HorasTrabajo { get; set; }
    
        public float CostoFabricacion { get; set; }
        public float CostoProveedor { get; set; }
    }
}
