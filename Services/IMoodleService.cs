using academinder.Models;

namespace academinder.Services
{
    public interface IMoodleService
    {
        // Método para validar usuario y obtener token
        Task<Usuario> LoginAsync(string username, string password);

        // Método para obtener las tareas/notificaciones
        Task<List<Notificacion>> GetNotificacionesAsync(string token);
    }
}