namespace AppRecoAmigo.Models
{
    // ============================================
    // Clase: Preferencia
    // Descripción: Representa una preferencia de un usuario
    // (por ejemplo: comida, película, música).
    // ============================================
    public class Preferencia
    {
        // Identificador único de la preferencia
        public int Id { get; set; }

        // Id del usuario al que pertenece esta preferencia
        public int UsuarioId { get; set; }

        // Tipo de preferencia: "Comida", "Película", "Música", etc.
        public string Categoria { get; set; }

        // Valor de la preferencia: "Pizza", "Terror", "Rock", etc.
        public string Valor { get; set; }
    }
}
