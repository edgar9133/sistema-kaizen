using System.ComponentModel.DataAnnotations;

namespace TallerKaizen.Models
{
    public class UsuarioForm
    {
        public string? Id { get; set; }
        [Required(ErrorMessage = "Ingrese Usuario")]
        public string UserName { get; set; }  

        [Display(Name = "Ingrese Password")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Ingrese Correo")]
        [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
        public string Correo { get; set; }

        public List<int> Departamentos { get; set; } = new();

        [Required(ErrorMessage = "Ingrese Rol")]
        [Display(Name = "Rol")]
        public int IdRol { get; set; }

    }
}
