// (c) Copyright 2025 Swiss Post Ltd.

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

    private void ClickStart(object sender, RoutedEventArgs e)
    {
        _viewMain.Start();
    }

    private void ClickStop(object sender, RoutedEventArgs e)
    {
        _viewMain.Stop();
    }

    private void ClickClear(object sender, RoutedEventArgs e)
    {
        _viewMain.Clear();
    }

    private void ClickErrors(object sender, RoutedEventArgs e)
    {
        _errorWindow.Show();
    }

    private void MouseEnterStart(object sender, RoutedEventArgs e)
    {
        _viewMain.MouseEnterStart();
    }

    private void MouseEnterStop(object sender, RoutedEventArgs e)
    {
        _viewMain.MouseEnterStop();
    }

    private void MouseEnterClear(object sender, RoutedEventArgs e)
    {
        _viewMain.MouseEnterClear();
    }
}
