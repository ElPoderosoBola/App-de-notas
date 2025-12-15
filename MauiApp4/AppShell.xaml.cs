namespace MauiApp4
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("notapage", typeof(NotaPage));
        }

        private async void OnNuevaNotaClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("notapage");
        }

        private async void OnCerrarSesionClicked(object sender, EventArgs e)
        {
            bool confirmar = await DisplayAlert("Cerrar Sesion", "¿Deseas cerrar sesion?", "Si", "No");
            
            if (confirmar)
            {
                Preferences.Remove("IsLoggedIn");
                Application.Current.MainPage = new NavigationPage(new LoginPage());
            }
        }
    }
}
