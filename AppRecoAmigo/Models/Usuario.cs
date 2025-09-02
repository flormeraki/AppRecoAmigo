namespace AppRecoAmigo.Models
{
    // ============================================
    // Clase: Usuario
    // Descripción: Representa a un usuario registrado en la app.
    // ============================================
    public class Usuario
    {
        // Identificador único del usuario
        public int Id { get; set; }

        // Nombre completo del usuario
        public string Nombre { get; set; }

        // Email del usuario, se usa para login/contacto
        public string Email { get; set; }

        // Contraseña del usuario (para MVP puede guardarse en texto plano)
        public string Contrasena { get; set; }
    }
}
