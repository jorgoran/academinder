using academinder.ViewModels; // Importamos la carpeta de los ViewModels

namespace academinder.Views;

public partial class NotificacionesPage : ContentPage
{
    // Pedimos el ViewModel en el paréntesis (Inyección de Dependencias)
    public NotificacionesPage(NotificacionesViewModel viewModel)
    {
        InitializeComponent();

        // CONEXIÓN CLAVE:
        // Aquí le decimos: "Tus datos para las tarjetas sácalos de este viewModel"
        BindingContext = viewModel;
    }
}