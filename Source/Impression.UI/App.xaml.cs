// (c) Copyright 2025 Swiss Post Ltd.

using Impression.UI.View;
using System.Windows;

namespace Impression.UI;

/// <summary>
/// Main entry point of the software
/// </summary>
public partial class App : Application
{
    private MainWindow _mainWindow;

    private void Application_Startup(object sender, StartupEventArgs e)
    {
        _mainWindow = new MainWindow();
        _mainWindow.Show();
    }

    private void Application_Exit(object sender, ExitEventArgs e)
    {
        _mainWindow.Stop();
    }
}
