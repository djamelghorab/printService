using Impression.UI.Wpf;
using log4net;
using log4net.Appender;
using log4net.Core;
using log4net.Filter;
using log4net.Repository.Hierarchy;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Input;

namespace Impression.UI.ViewModel;

public class ViewError : INotifyPropertyChanged
{
    private string _errorEnum;
    private string _message;
    private string _description;
    private string _detail;
    private int _counter;

    public event PropertyChangedEventHandler PropertyChanged = delegate { };

    public ICommand OpenLogErrorFileCommand { get; private set; }

    public ViewError()
    {
    }

    public ViewError(string errorEnum, string message, string description, string detail)
    {
        _errorEnum = errorEnum;
        _message = message;
        _description = description;
        _detail = detail;

        OpenLogErrorFileCommand = new RelayCommand(_ => true, _ => OpenLogErrorFile());
    }

    public string ErrorEnum
    {
        get => _errorEnum;
        set
        {
            _errorEnum = value;
            PropertyChanged(this, new PropertyChangedEventArgs("ErrorEnum"));
        }
    }

    public string Message
    {
        get => _message;
        set
        {
            _message = value;
            PropertyChanged(this, new PropertyChangedEventArgs("Message"));
        }
    }

    public string Description
    {
        get => _description;
        set
        {
            _description = value;
            PropertyChanged(this, new PropertyChangedEventArgs("Description"));
        }
    }

    public string Detail
    {
        get => _detail;
        set
        {
            _detail = value;
            PropertyChanged(this, new PropertyChangedEventArgs("Detail"));
        }
    }

    public int Counter
    {
        get => _counter;
        set
        {
            _counter = value;
            PropertyChanged(this, new PropertyChangedEventArgs("Counter"));
        }
    }

    private void OpenLogErrorFile()
    {
        var appenders = ((Hierarchy)LogManager.GetRepository())
                                     .Root.Appenders.OfType<FileAppender>();

        foreach (var appender in appenders)
        {
            if (appender.FilterHead == null)
            {
                continue;
            }

            var filterHead = (LevelRangeFilter)appender.FilterHead;

            if (filterHead.LevelMax == Level.Error &&
                filterHead.LevelMin == Level.Error)
            {
                string filePath = appender.File;

                if (File.Exists(filePath))
                {
                    Process.Start("C:\\Windows\\explorer.exe", filePath);
                }

                return;
            }
        }
    }
}