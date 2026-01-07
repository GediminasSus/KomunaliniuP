namespace KomunaliniuP;
using KomunaliniuP.Common;
using KomunaliniuP.Data;
using KomunaliniuP.Data.Repsitory;

internal static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainWindow());
    }
}
