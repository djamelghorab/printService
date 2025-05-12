// (c) Copyright 2025 Swiss Post Ltd.

using Impression.UI.ViewModel;
using System.Windows;

namespace Impression.UI.View;

public partial class ErrorWindow : Window
{
    private readonly ViewMain _viewMain;

    public ErrorWindow(ViewMain viewMain)
    {
        InitializeComponent();

        _viewMain = viewMain;

        DataContext = _viewMain;
    }
}
