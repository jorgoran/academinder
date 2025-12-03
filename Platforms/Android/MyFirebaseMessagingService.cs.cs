using Android.App;
using Android.Content;
using Android.OS;
using AndroidX.Core.App;
using Firebase.Messaging;
using Debug = System.Diagnostics.Debug; // SOLUCIÓN al error CS0104

namespace academinder
{
    [Service(Exported = true)]
    [IntentFilter(new[] { "com.google.firebase.MESSAGING_EVENT" })]
    public class MyFirebaseMessagingService : FirebaseMessagingService
    {
        const string CHANNEL_ID = "default_notification_channel_id";

        public override void OnNewToken(string token)
        {
            base.OnNewToken(token);
            Debug.WriteLine($"🔥 NUEVO TOKEN FCM: {token}");

            // Aquí enviarías el token a tu backend Spring Boot
            // Preferences.Set("fcm_token", token);
        }

        public override void OnMessageReceived(RemoteMessage message)
        {
            base.OnMessageReceived(message);

            Debug.WriteLine("📩 MENSAJE RECIBIDO DE FIREBASE");
            Debug.WriteLine($"From: {message.From}");

            // Extraer título y mensaje
            string titulo = message.GetNotification()?.Title ?? "Nueva Notificación";
            string cuerpo = message.GetNotification()?.Body ?? "";

            Debug.WriteLine($"Título: {titulo}");
            Debug.WriteLine($"Cuerpo: {cuerpo}");

            // Si vienen datos personalizados
            if (message.Data.Count > 0)
            {
                Debug.WriteLine("📦 Datos personalizados:");
                foreach (var item in message.Data)
                {
                    Debug.WriteLine($"  {item.Key} = {item.Value}");
                }
            }

            // Mostrar notificación
            MostrarNotificacion(titulo, cuerpo);
        }

        void MostrarNotificacion(string titulo, string mensaje)
        {
            var intent = new Intent(this, typeof(MainActivity));
            intent.AddFlags(ActivityFlags.ClearTop);
            intent.PutExtra("from_notification", "true");

            var pendingIntentFlags = Build.VERSION.SdkInt >= BuildVersionCodes.S
                ? PendingIntentFlags.Immutable
                : PendingIntentFlags.UpdateCurrent;

            var pendingIntent = PendingIntent.GetActivity(
                this,
                0,
                intent,
                pendingIntentFlags
            );

            // Usar un icono del sistema que siempre existe
            var notificationBuilder = new NotificationCompat.Builder(this, CHANNEL_ID)
                .SetSmallIcon(Android.Resource.Drawable.IcDialogInfo) // SOLUCIÓN al error CS0117
                .SetContentTitle(titulo)
                .SetContentText(mensaje)
                .SetAutoCancel(true)
                .SetPriority(NotificationCompat.PriorityHigh)
                .SetVibrate(new long[] { 0, 500, 200, 500 })
                .SetContentIntent(pendingIntent);

            var notificationManager = NotificationManagerCompat.From(this);

            // Crear canal de notificación (Android 8.0+)
            if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
            {
                var channel = new NotificationChannel(
                    CHANNEL_ID,
                    "Notificaciones Academinder",
                    NotificationImportance.High
                )
                {
                    Description = "Notificaciones de tareas y eventos de Moodle"
                };
                notificationManager.CreateNotificationChannel(channel);
            }

            Debug.WriteLine("✅ Mostrando notificación");
            notificationManager.Notify(new Random().Next(), notificationBuilder.Build());
        }
    }
}