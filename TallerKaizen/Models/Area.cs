using System.ComponentModel.DataAnnotations;

namespace TallerKaizen.Models
{
    public class Area
    {
        public int? Id { get; set; }
        [Required(ErrorMessage = "Ingrese Nivel 3")]
        public string Nivel3 { get; set; }
        [Required(ErrorMessage = "Ingrese Nivel 2")]

        public string Nivel2 { get; set; }
        [Required(ErrorMessage = "Ingrese Nivel 1")]

        public string Nivel1 { get; set; }
        public string? Estatus { get; set; }
        public DateTime? FechaAlta { get; set; }
        public DateTime? FechaBaja { get; set; }
    }
}
