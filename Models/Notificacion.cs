using System;
using SQLite;
namespace academinder.Models
{
    public class Notificacion
    {
        [PrimaryKey]
        public string Id { get; set; }
        public string Titulo { get; set; } // Ej: "Tarea S7"
        public string Mensaje { get; set; } // Ej: "Subir archivo..."
        public DateTime FechaVencimiento { get; set; }
        public bool EsUrgente { get; set; } // Para pintar rojo si es urgente

        // --- Propiedades "inteligentes" para la vista ---

        // Calcula si vence hoy, mañana o muestra la fecha
        [Ignore]
        public string FechaRelativa
        {
            get
            {
                var dias = (FechaVencimiento - DateTime.Now).TotalDays;
                if (dias < 0) return "Vencida";
                if (dias < 1) return "Vence Hoy";
                if (dias < 2) return "Vence Mañana";
                return FechaVencimiento.ToString("dd MMM");
            }
        }

        // Devuelve un color Rojo si es urgente, o Azul si es normal
        [Ignore]
        public string ColorFecha => EsUrgente ? "#D32F2F" : "#2B4F7F";
    }
}