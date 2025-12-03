using academinder.Models;
using System.Text;
using System.Text.Json; // Usaremos este para leer la respuesta
using System.Net.Http.Json;

namespace academinder.Services
{
    public class MoodleService : IMoodleService
    {
        // 🔴 IP 10.0.2.2 es para que el Emulador vea tu PC (localhost)
        //private const string BACKEND_URL = "http://192.168.20.37:8080/api/login-sync";
        private const string BACKEND_URL = "http://192.168.20.37:8080";


        private readonly HttpClient _httpClient;
        private readonly DatabaseService _dbService; // <--- Agregamos esto

        

        // Inyectamos también la Base de Datos Local
        public MoodleService(DatabaseService dbService)
        {
            _dbService = dbService;
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
            //_httpClient.BaseAddress = new Uri(BACKEND_URL);
        }

        public async Task<Usuario> LoginAsync(string username, string password)
        {
            try
            {
                // 1. Obtener el token de notificaciones del celular
                var fcmToken = await Plugin.Firebase.CloudMessaging.CrossFirebaseCloudMessaging.Current.GetTokenAsync();

                var datos = new
                {
                    usuario = username,
                    password = password,
                    fcmToken = fcmToken
                };

                //var jsonContent = new StringContent(JsonSerializer.Serialize(datos), Encoding.UTF8, "application/json");


                // 2. Llamar a Spring Boot
                var response = await _httpClient.PostAsync(BACKEND_URL, jsonContent);
                //var response = await _httpClient.PostAsJsonAsync("/api/login-sync", datos);

                if (response.IsSuccessStatusCode)
                {
                    // 3. Leer la respuesta del servidor
                    // Esperamos un JSON así: { "status": "success", "resumen": "Tienes 5 tareas..." }
                    var resultado = await response.Content.ReadFromJsonAsync<JsonElement>();

                    string mensajeResumen = "Bienvenido a Academinder"; // Valor por defecto

                    if (resultado.TryGetProperty("resumen", out var resumenElement))
                    {
                        mensajeResumen = resumenElement.GetString();
                    }

                    // 4. ¡GUARDAR EN SQLITE! (Aquí ocurre la magia)
                    // Guardamos el aviso en el historial del celular
                    await _dbService.GuardarNotificacionAsync(new Notificacion
                    {
                        Titulo = "Sincronización Moodle",
                        Mensaje = mensajeResumen,
                        FechaVencimiento = DateTime.Now,
                        EsUrgente = true
                    });

                    Console.WriteLine("✅ Datos guardados en SQLite localmente.");

                    return new Usuario { Username = username, TokenMoodle = "conectado" };
                }
                else
                {
                    Console.WriteLine($"❌ Error Backend: {response.StatusCode}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Excepción: {ex.Message}");
                return null;
            }
        }

        public async Task<List<Notificacion>> GetNotificacionesAsync(string token)
        {
            // Por ahora devolvemos lista vacía, ya que los datos se cargan desde la BD local
            return new List<Notificacion>();
        }
    }
}