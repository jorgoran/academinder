using Microsoft.Extensions.Logging;
using academinder.Views;
using academinder.ViewModels;
using academinder.Services;
using Plugin.Firebase.CloudMessaging;
using Microsoft.Maui.LifecycleEvents;

namespace academinder
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Configuración de ciclo de vida (Lo dejamos simple)
            builder.ConfigureLifecycleEvents(events =>
            {
#if ANDROID
                events.AddAndroid(android => android.OnCreate((activity, state) =>
                {
                    // HE BORRADO LA LÍNEA DE CROSSFIREBASE QUE DABA ERROR.
                    // La inicialización ya la hace MainActivity.cs
                }));
#endif
            });

            // Servicios

            // ... (Configuración de eventos de ciclo de vida) ...

            // 1. PRIMERO: Registrar la Base de Datos Local (Porque otros la necesitan)
            builder.Services.AddSingleton<DatabaseService>();

            // 2. LUEGO: Registrar el Servicio de Moodle
            builder.Services.AddSingleton<IMoodleService, MoodleService>();

            // 3. FINALMENTE: Vistas y ViewModels
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<LoginViewModel>();

            builder.Services.AddTransient<NotificacionesPage>();
            builder.Services.AddTransient<NotificacionesViewModel>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}