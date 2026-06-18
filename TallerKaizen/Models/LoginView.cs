using System.ComponentModel.DataAnnotations;

namespace TallerKaizen.Models
{
    public class LoginView
    {
        [Required(ErrorMessage = "Usuario es obligatorio")]
        [Display(Name = "Usuario")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; }
        public string Rol { get; set; }
    }
}
