// (c) Copyright 2025 Swiss Post Ltd.

using System.ComponentModel;

namespace Impression.UI.ViewModel;

public class ViewWarning : INotifyPropertyChanged
{
    private string _warningEnum;
    private string _message;
    private string _description;
    private string _detail;
    private int _counter;

    public event PropertyChangedEventHandler PropertyChanged = delegate { };

    public ViewWarning()
    {
    }

    public ViewWarning(string warningEnum, string message, string description, string detail)
    {
        _warningEnum = warningEnum;
        _message = message;
        _description = description;
        _detail = detail;
    }

    public string WarningEnum
    {
        get => _warningEnum;
        set
        {
            _warningEnum = value;
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(WarningEnum)));
        }
    }

    public string Message
    {
        get => _message;
        set
        {
            _message = value;
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(Message)));
        }
    }

    public string Description
    {
        get => _description;
        set
        {
            _description = value;
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(Description)));
        }
    }

    public string Detail
    {
        get => _detail;
        set
        {
            _detail = value;
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(Detail)));
        }
    }

    public int Counter
    {
        get => _counter;
        set
        {
            _counter = value;
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(Counter)));
        }
    }
}