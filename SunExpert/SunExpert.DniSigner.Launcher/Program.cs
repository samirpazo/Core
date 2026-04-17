using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace SunExpert.DniSigner.Launcher
{
    public class Program
    {
        public static void Main()
        {
            try
            {
                // Obtiene la ruta donde se está ejecutando este launcher.
                string launcherPath = Assembly.GetExecutingAssembly().Location;
                // Combina con el nombre del ejecutable principal.
                // Asume que el launcher y el host están en el mismo directorio.
                string targetApp = Path.Combine(Path.GetDirectoryName(launcherPath), "SunExpert.DniSignerHost.exe");

                // Lanza la aplicación principal.
                Process.Start(targetApp);
            }
            catch
            {
                // Manejo de errores simple.
            }
        }
    }
}
