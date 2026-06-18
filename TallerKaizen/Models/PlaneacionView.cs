using System.ComponentModel.DataAnnotations;

namespace TallerKaizen.Models
{
    public class PlaneacionView
    {
        public int? SelectedYear { get; set; }
        public int? SelectedMonth { get; set; }
        public DateTime? SelectedWeek { get; set; }
        public List<EmpleadoHorasView> Empleados { get; set; } = new();
    }

    public class EmpleadoHorasView
    {
        public string IdUser { get; set; }
        public string UserName { get; set; }
        public List<DiaTrabajo> HorasDias { get; set; } = new();
    }

    public class DiaTrabajo
    {
        public DateTime Fecha { get; set; }
        [Range(0, 24, ErrorMessage = "Las horas deben estar entre 0 y 24")]
        public decimal Horas { get; set; }
    }
}
