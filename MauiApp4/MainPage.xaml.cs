using MauiApp4.DataLayer;

namespace MauiApp4
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            CargarNotas();
        }

        private void CargarNotas()
        {
            var notas = RepositorioNotas.ObtenerNotas();
            NotasCollectionView.ItemsSource = notas.OrderByDescending(n => n.Fecha).ToList();
        }

        private async void OnNuevaNotaClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("notapage");
        }

        private async void OnNotaSeleccionada(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Nota notaSeleccionada)
            {
                await Shell.Current.GoToAsync($"notapage?id={notaSeleccionada.Id}");
                NotasCollectionView.SelectedItem = null;
            }
        }

        private async void OnEliminarNotaClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is Nota nota)
            {
                bool confirmar = await DisplayAlert("Eliminar Nota", "¿Estas seguro de que quieres eliminar esta nota?", "Si", "No");

                if (confirmar)
                {
                    RepositorioNotas.EliminarNota(nota);
                    CargarNotas();
                }
            }
        }
    }
}
