using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TallerKaizen.Models
{
    public class OrdenUsuario
    {
        public int IdOrden { get; set; }
        public int IdArea { get; set; }
        [Required(ErrorMessage = "*Ingresa motivo")]
        [StringLength(maximumLength: 50, ErrorMessage = "No puede ser mayor a {1} caracteres")]
        public string Motivo { get; set; }
        [Required(ErrorMessage = "*Ingresa titulo")]
        [StringLength(maximumLength: 40, ErrorMessage = "No puede ser mayor a {1} caracteres")]
        public string Titulo { get; set; }
        [Display(Name = "Tipo de requerimiento")]
        [Required(ErrorMessage = "*Ingresa requerimiento")]
        public int IdTipoRequerimiento{ get; set; }        

        [FechaMayorAActual(ErrorMessage = "La fecha debe ser mayor a la fecha actual")]
        [Display(Name = "Fecha requerida")]
        public DateTime FechaRequerida { get; set; }
        public DateTime FechaAlta { get; set; }
        [Required(ErrorMessage = "* Ingresa Descripción")]
        [StringLength(maximumLength: 250, ErrorMessage = "La descripción supera el limite de carácteres")]
        public string Descripcion { get; set; }
        public Imagen? Imagen1 {  get; set; }
        public Imagen? Imagen2 { get; set; }
        public Imagen? Imagen3 { get; set; }
        public string? IdUsuario { get; set; }
        public string? UserName { get; set; }
        [Display(Name = "Departamento")]
        [Required(ErrorMessage = "*Ingresa Departamento")]
        public int IdDepartamento { get; set; }
    }
    public class FechaMayorAActualAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            if (value is DateTime fecha)
            {
                return fecha > DateTime.Now;
            }
            return false;
        }
    }
}
