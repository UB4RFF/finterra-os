using System.Windows;
using Finterra.Desktop.Ui;

namespace Finterra.Desktop;

internal static class Program
{
    [STAThread]
    private static int Main()
    {
        var app = new Application();
        var window = new MainWindow();
        return app.Run(window);
    }
}
