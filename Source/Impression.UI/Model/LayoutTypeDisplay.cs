// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Enums;
using System.ComponentModel;

namespace Impression.UI.Model;

public class LayoutTypeDisplay : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler PropertyChanged = delegate { };

    public LayoutType Type { get; set; }

    private string _nativeName;
    public string NativeName
    {
        get => _nativeName;
        set
        {
            _nativeName = value;
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(NativeName)));
        }
    }
}