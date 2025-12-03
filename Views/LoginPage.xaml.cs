using academinder.ViewModels; // Importante para encontrar el ViewModel

namespace academinder.Views;

public partial class LoginPage : ContentPage
{
    // Modificamos el paréntesis para pedir el ViewModel
    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();

        // AQUÍ ESTÁ EL TRUCO:
        // Le decimos a la página: "Tus datos vienen de este viewModel"
        BindingContext = viewModel;
    }
}