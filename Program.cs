namespace Tarea22_Catalogo;

internal static class Program
{
    /// <summary>
    /// Punto de entrada. Argumentos opcionales:
    ///   --captura carpeta   ejecuta los 6 casos de prueba del reporte y guarda una captura PNG de cada uno.
    /// </summary>
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        if (args.Length >= 2 && args[0] == "--captura")
        {
            Capturas.Generar(args[1]);
            return;
        }
        Application.Run(new FormPrincipal());
    }
}
