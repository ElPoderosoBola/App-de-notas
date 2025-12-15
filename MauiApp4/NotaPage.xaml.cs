using MauiApp4.DataLayer;

namespace MauiApp4
{
    [QueryProperty(nameof(NotaId), "id")]
    public partial class NotaPage : ContentPage
    {
        private string notaId;
        private Nota notaActual;

        public string NotaId
        {
            get => notaId;
            set
            {
                notaId = value;
                CargarNota();
            }
        }

        public NotaPage()
        {
            InitializeComponent();
        }

        private void CargarNota()
        {
            if (!string.IsNullOrEmpty(notaId))
            {
                var notas = RepositorioNotas.ObtenerNotas();
                notaActual = notas.FirstOrDefault(n => n.Id == notaId);

                if (notaActual != null)
                {
                    EntryTitulo.Text = notaActual.Titulo;
                    EditorTexto.Text = notaActual.Texto;
                }
            }
        }

        private async void OnGuardarClicked(object sender, EventArgs e)
        {
            if (notaActual == null)
            {
                notaActual = new Nota
                {
                    Id = Guid.NewGuid().ToString(),
                    Fecha = DateTime.Now
                };
            }

            notaActual.Titulo = EntryTitulo.Text;
            notaActual.Texto = EditorTexto.Text;
            notaActual.Fecha = DateTime.Now;

            RepositorioNotas.GuardarNota(notaActual);

            await Shell.Current.GoToAsync("..");
        }

        private async void OnEliminarClicked(object sender, EventArgs e)
        {
            if (notaActual != null)
            {
                RepositorioNotas.EliminarNota(notaActual);
            }

            await Shell.Current.GoToAsync("..");
        }
    }
}
