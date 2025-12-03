using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using academinder.Services; // Asegúrate de tener esto
using Plugin.Firebase.CloudMessaging;

namespace academinder.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        // Usamos IMoodleService, que ahora apunta a tu Spring Boot
        private readonly IMoodleService _moodleService;

        [ObservableProperty] public partial string Usuario { get; set; }
        [ObservableProperty] public partial string Password { get; set; }
        [ObservableProperty] public partial bool IsBusy { get; set; }

        public LoginViewModel(IMoodleService moodleService)
        {
            _moodleService = moodleService;
        }

        [RelayCommand]
        async Task Login()
        {
            if (IsBusy) return;

            // Validación básica de campos vacíos
            if (string.IsNullOrWhiteSpace(Usuario) || string.IsNullOrWhiteSpace(Password))
            {
                await Shell.Current.DisplayAlert("Error", "Por favor ingresa usuario y contraseña", "OK");
                return;
            }

            IsBusy = true;

            try
            {
                // 1. OBTENER TOKEN FCM (El identificador del celular)
                await CrossFirebaseCloudMessaging.Current.CheckIfValidAsync();
                var fcmToken = await CrossFirebaseCloudMessaging.Current.GetTokenAsync();

                // Debug: Ver el token en consola por si acaso
                Console.WriteLine($"🔥 Token FCM a enviar: {fcmToken}");

                // 2. ENVIAR A SPRING BOOT (Login + Registro de Token)
                // El servicio MoodleService se encarga de llamar a tu API Java
                var usuarioLogueado = await _moodleService.LoginAsync(Usuario, Password); // El token se envía dentro de este método ahora

                if (usuarioLogueado != null)
                {
                    // 3. ÉXITO: Navegar a la pantalla principal
                    await Shell.Current.GoToAsync("//NotificacionesPage");
                }
                else
                {
                    await Shell.Current.DisplayAlert("Error de Acceso", "Credenciales incorrectas o error en el servidor.", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Ocurrió un problema: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}