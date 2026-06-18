namespace TallerKaizen.Models
{
    public class UsuarioResponse
    {
        public string Id { get; set; }
        public string UserName {  get; set; }
        public string Rol { get; set; }
        public string Email {  get; set; }
        public string  PasswordHash { get; set; }
    }
}
