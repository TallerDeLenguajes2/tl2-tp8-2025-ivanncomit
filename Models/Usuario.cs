namespace TPTDL2.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string User { get; set; } // Nombre de usuario para loguearse
        public string Pass { get; set; } // Contraseña
        public string Rol { get; set; }  // "Administrador" o "Cliente"
    }
}