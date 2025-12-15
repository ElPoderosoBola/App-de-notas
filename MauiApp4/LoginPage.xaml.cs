using Microsoft.Maui.Controls;

namespace MauiApp4
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnEntrarClicked(object sender, EventArgs e)
        {
            string usuario = EntryUsuario.Text;
            string contrasena = EntryContrasena.Text;

            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contrasena))
            {
                await DisplayAlert("Error", "Por favor, completa todos los campos", "OK");
                return;
            }

            if (usuario == "admin" && contrasena == "1234")
            {

                Preferences.Set("IsLoggedIn", true);


                Application.Current.MainPage = new AppShell();
            }
            else
            {

                await DisplayAlert("Acceso Denegado", "El usuario o la contraseña no son correctos.", "Inténtalo de nuevo");


                EntryContrasena.Text = string.Empty;
            }
        }
    }
}