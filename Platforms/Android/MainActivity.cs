using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Plugin.Firebase.CloudMessaging;
using Firebase;
using Debug = System.Diagnostics.Debug; // Evitar ambigüedad

namespace academinder
{
    [Activity(
        Theme = "@style/Maui.SplashTheme",
        MainLauncher = true,
        LaunchMode = LaunchMode.SingleTop,
        ConfigurationChanges = ConfigChanges.ScreenSize
            | ConfigChanges.Orientation
            | ConfigChanges.UiMode
            | ConfigChanges.ScreenLayout
            | ConfigChanges.SmallestScreenSize
            | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // Inicialización segura de Firebase
            try
            {
                if (FirebaseApp.Instance == null)
                {
                    FirebaseApp.InitializeApp(this);
                    Debug.WriteLine("✅ Firebase inicializado correctamente");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"⚠️ Error iniciando Firebase: {ex.Message}");
            }

            // Crear canal de notificaciones ANTES de cualquier cosa
            CrearCanalDeNotificaciones();

            // Suscribirse a evento de notificación tocada
            CrossFirebaseCloudMessaging.Current.NotificationTapped += Current_NotificationTapped;

            // Solicitar permiso de notificaciones (Android 13+)
            if (Build.VERSION.SdkInt >= BuildVersionCodes.Tiramisu)
            {
                RequestPermissions(new[] {
                    Android.Manifest.Permission.PostNotifications
                }, 0);
            }

            // Manejar notificación que abrió la app
            HandleIntent(Intent);
        }

        private void CrearCanalDeNotificaciones()
        {
            if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
            {
                var channelId = "default_notification_channel_id";
                var channelName = "Notificaciones Academinder";
                var channelDescription = "Notificaciones de tareas y recordatorios";

                var channel = new NotificationChannel(channelId, channelName, NotificationImportance.High)
                {
                    Description = channelDescription
                };

                var notificationManager = (NotificationManager)GetSystemService(NotificationService);
                notificationManager?.CreateNotificationChannel(channel);

                Debug.WriteLine("✅ Canal de notificaciones creado");
            }
        }

        protected override void OnNewIntent(Intent? intent)
        {
            base.OnNewIntent(intent);
            HandleIntent(intent);
        }

        void HandleIntent(Intent? intent)
        {
            if (intent?.Extras != null)
            {
                Debug.WriteLine("📦 Datos de la notificación:");
                foreach (var key in intent.Extras.KeySet())
                {
                    var value = intent.Extras.GetString(key);
                    Debug.WriteLine($"  {key} = {value}");
                }
            }
        }

        // SOLUCIÓN al error CS1061: Simplificar el manejador
        private void Current_NotificationTapped(object? sender, Plugin.Firebase.CloudMessaging.EventArgs.FCMNotificationTappedEventArgs e)
        {
            Debug.WriteLine("🔔 Usuario tocó la notificación");

            // Navegar a la página de notificaciones
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                try
                {
                    await Shell.Current.GoToAsync("//NotificacionesPage");
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error navegando: {ex.Message}");
                }
            });
        }

        protected override void OnDestroy()
        {
            CrossFirebaseCloudMessaging.Current.NotificationTapped -= Current_NotificationTapped;
            base.OnDestroy();
        }
    }
}