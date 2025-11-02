using System.IO;
using System.Threading.Tasks;

namespace TallerS1_Jgualotuna.Services
{
    public static class ArchivoService
    {
        public static async Task GuardarAsync(string contenido)
        {
            string ruta = Path.Combine(FileSystem.AppDataDirectory, "Registro.txt");
            await File.WriteAllTextAsync(ruta, contenido);
        }
    }
}
