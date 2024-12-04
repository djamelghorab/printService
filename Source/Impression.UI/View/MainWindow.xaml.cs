using Impression.UI.ViewModel;
using System.Windows;

namespace Impression.UI.View;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly ViewMain _viewMain;
    private readonly ErrorWindow _errorWindow;

    public MainWindow()
    {
        InitializeComponent();

        _viewMain = new ViewMain();
        Title = _viewMain.Title;

        _errorWindow = new ErrorWindow(_viewMain);

        DataContext = _viewMain;

        SizeChanged += _viewMain.WindowSizeChanged;
    }

    public void Stop()
    {
        _viewMain.Stop();
    }

    private void clickStart(object sender, RoutedEventArgs e)
    {
        _viewMain.Start();
    }

    private void clickStop(object sender, RoutedEventArgs e)
    {
        _viewMain.Stop();
    }

    private void clickClear(object sender, RoutedEventArgs e)
    {
        _viewMain.Clear();
    }

    private void clickErrors(object sender, RoutedEventArgs e)
    {
        _errorWindow.Show();
    }

    private void mouseEnterStart(object sender, RoutedEventArgs e)
    {
        _viewMain.MouseEnterStart();
    }

    private void mouseEnterStop(object sender, RoutedEventArgs e)
    {
        _viewMain.MouseEnterStop();
    }

    private void mouseEnterClear(object sender, RoutedEventArgs e)
    {
        _viewMain.MouseEnterClear();
    }
}
