using SQLite;
using academinder.Models;

namespace academinder.Services
{
    public class DatabaseService
    {
        // Nombre del archivo de base de datos dentro del celular
        private const string DB_NAME = "academinder_local.db3";
        private readonly SQLiteAsyncConnection _database;

        public DatabaseService()
        {
            // Buscamos la ruta segura en Android (o iOS) para guardar el archivo
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, DB_NAME);

            // Conectamos
            _database = new SQLiteAsyncConnection(dbPath);

            // ¡IMPORTANTE! Esto crea la tabla si no existe. Si ya existe, no hace nada.
            _database.CreateTableAsync<Notificacion>().Wait();
        }

        // 1. LEER: Obtener todas las notificaciones guardadas
        public async Task<List<Notificacion>> GetNotificacionesAsync()
        {
            return await _database.Table<Notificacion>()
                                  // Ordenamos para ver las más nuevas primero
                                  .OrderByDescending(x => x.FechaVencimiento)
                                  .ToListAsync();
        }

        // 2. GUARDAR: Insertar una nueva o actualizar si ya existe
        public async Task GuardarNotificacionAsync(Notificacion notif)
        {
            if (string.IsNullOrEmpty(notif.Id))
            {
                // Si no tiene ID, es nueva (aunque en tu caso vendrán con ID del servidor)
                notif.Id = Guid.NewGuid().ToString();
            }

            // InsertOrReplace es genial: Si ya existe la actualiza, si no, la crea.
            await _database.InsertOrReplaceAsync(notif);
        }

        // 3. BORRAR: Eliminar una específica
        public async Task BorrarNotificacionAsync(Notificacion notif)
        {
            await _database.DeleteAsync(notif);
        }

        // 4. LIMPIAR TODO (Por si cierras sesión)
        public async Task BorrarTodoAsync()
        {
            await _database.DeleteAllAsync<Notificacion>();
        }
    }
}