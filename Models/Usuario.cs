namespace academinder.Models
{
    public class Usuario
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string TokenMoodle { get; set; } // Aquí guardaremos la llave que nos dé Moodle
        public string NombreCompleto { get; set; }
        public string FotoUrl { get; set; } // Para mostrar la cara del estudiante en el menú
    }
}