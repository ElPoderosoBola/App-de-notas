using System.Text.Json;

namespace MauiApp4.DataLayer
{
    public static class RepositorioNotas
    {
        private static string rutaArchivo = Path.Combine(FileSystem.AppDataDirectory, "notas.json");

        public static List<Nota> ObtenerNotas()
        {
            if (!File.Exists(rutaArchivo))
            {
                return new List<Nota>();
            }

            string json = File.ReadAllText(rutaArchivo);
            return JsonSerializer.Deserialize<List<Nota>>(json) ?? new List<Nota>();
        }

        public static void GuardarNota(Nota nota)
        {
            List<Nota> notas = ObtenerNotas();
            
            var notaExistente = notas.FirstOrDefault(n => n.Id == nota.Id);
            if (notaExistente != null)
            {
                notas.Remove(notaExistente);
            }
            
            notas.Add(nota);
            
            string json = JsonSerializer.Serialize(notas);
            File.WriteAllText(rutaArchivo, json);
        }

        public static void EliminarNota(Nota nota)
        {
            List<Nota> notas = ObtenerNotas();
            var notaEliminar = notas.FirstOrDefault(n => n.Id == nota.Id);
            
            if (notaEliminar != null)
            {
                notas.Remove(notaEliminar);
                string json = JsonSerializer.Serialize(notas);
                File.WriteAllText(rutaArchivo, json);
            }
        }
    }
}
