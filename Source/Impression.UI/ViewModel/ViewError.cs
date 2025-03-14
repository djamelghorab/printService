// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Extensions;
using Impression.UI.Wpf;
using log4net;
using log4net.Appender;
using log4net.Core;
using log4net.Filter;
using log4net.Repository.Hierarchy;
using System;
using System.ComponentModel;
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
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(ErrorEnum)));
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

                var fileUri = new Uri(appender.File);
                fileUri.OpenInWindowsExplorer();
                return;
            }
        }
    }
}