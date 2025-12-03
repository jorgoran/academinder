using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using academinder.Models;
using academinder.Services;

namespace academinder.ViewModels
{
    public partial class NotificacionesViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;

        // --- CORRECCIÓN AQUÍ ---
        // Antes: [ObservableProperty] ObservableCollection<Notificacion> listaNotificaciones;
        // Ahora (Forma recomendada):
        [ObservableProperty]
        public partial ObservableCollection<Notificacion> ListaNotificaciones { get; set; }
        // -----------------------

        public NotificacionesViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            ListaNotificaciones = new ObservableCollection<Notificacion>(); // Inicializar para evitar null

            Task.Run(async () => await CargarNotificaciones());
        }

        [RelayCommand]
        public async Task CargarNotificaciones()
        {
            var notificacionesGuardadas = await _databaseService.GetNotificacionesAsync();

            // Asegurar que la lista no sea nula antes de limpiar
            if (ListaNotificaciones == null)
                ListaNotificaciones = new ObservableCollection<Notificacion>();

            ListaNotificaciones.Clear();

            foreach (var nota in notificacionesGuardadas)
            {
                ListaNotificaciones.Add(nota);
            }
        }
    }
}