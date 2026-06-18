using System.ComponentModel.DataAnnotations;

namespace TallerKaizen.Models
{
    public class Usuario
    {
        public string? Id { get; set; }
        public string UserName { get; set; }

        [Required(ErrorMessage = "Ingrese Password")]

        public string Password { get; set; }
        [Required(ErrorMessage = "Ingrese Correo")]
        [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]

        public string Email { get; set; }
        public IEnumerable<Departamento> Departamentos { get; set; }
        [Required(ErrorMessage = "Ingrese Rol")]
        [Display(Name = "Rol")]
        public int IdRol { get; set; }
        public string? Rol { get; set; }

    }
}
