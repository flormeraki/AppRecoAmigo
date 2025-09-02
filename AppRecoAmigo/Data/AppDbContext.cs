// ============================================
// Clase: AppDbContext
// Descripción: Conecta el proyecto C# con la base de datos SQLite.
//              Permite trabajar con las tablas de Usuario y Preferencia
// ============================================

using Microsoft.EntityFrameworkCore;           // Librería para trabajar con bases de datos
using AppRecoAmigo.Models;                     // Para poder usar Usuario y Preferencia

namespace AppRecoAmigo.Data
{
    public class AppDbContext : DbContext
    {
        // Representa la tabla de usuarios en la base de datos
        public DbSet<Usuario> Usuarios { get; set; }

        // Representa la tabla de preferencias en la base de datos
        public DbSet<Preferencia> Preferencias { get; set; }

        // Configura la conexión a la base de datos SQLite
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            // Se indica la ruta y el archivo de la base de datos
            options.UseSqlite("Data Source=database/database.db");
        }
    }
}
