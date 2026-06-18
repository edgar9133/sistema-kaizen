using System.ComponentModel.DataAnnotations;

namespace TallerKaizen.Models
{
    public class Departamento
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "*Ingresa Nombre")]
        [StringLength(maximumLength: 20, ErrorMessage = "No puede ser mayor a {1} caracteres")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "*Ingresa Sub Nombre")]
        [StringLength(maximumLength: 20, ErrorMessage = "No puede ser mayor a {1} caracteres")]
        [Display(Name = "Sub Nombre")]
        public string SubNombre { get; set; }
        [Required(ErrorMessage = "*Ingresa nomenclatura")]
        [StringLength(maximumLength: 5, ErrorMessage = "No puede ser mayor a {1} caracteres")]
        public string Nomenclatura { get; set; }
        public string? Estatus { get; set; }
        public DateTime? FechaAlta { get; set; }
        public DateTime? FechaBaja { get; set; }
    }
}
