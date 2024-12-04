using Impression.UI.Model;
using Impression.UI.Resources.Localization;
using Impression.UI.Translation;
using Impression.UI.Wpf;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows.Input;

namespace Impression.UI.ViewModel;

public class ViewFile : INotifyPropertyChanged
{
    private readonly ModelImpression _modelImpression;

    private string _status;
    private string _run;
    private string _background;
    private static int _height;
    private static int _width;

    public event PropertyChangedEventHandler PropertyChanged = delegate { };
    public static event EventHandler<PropertyChangedEventArgs> StaticPropertyChanged = delegate { };

    public string Name { get; set; }

    public string Status
    {
        get => _status;
        set
        {
            _status = value;
            PropertyChanged(this, new PropertyChangedEventArgs("Status"));
        }
    }

    public string Run
    {
        get => _run;
        set
        {
            _run = value;
            PropertyChanged(this, new PropertyChangedEventArgs("Run"));
        }
    }

    public string Background
    {
        get => _background;
        set
        {
            _background = value;
            PropertyChanged(this, new PropertyChangedEventArgs("Background"));
        }
    }

    public static int Height
    {
        get => _height;
        set
        {
            _height = value;
            StaticPropertyChanged(typeof(ViewFile), new PropertyChangedEventArgs("Height"));
        }
    }

    public static int Width
    {
        get => _width;
        set
        {
            _width = value;
            StaticPropertyChanged(typeof(ViewFile), new PropertyChangedEventArgs("Width"));
        }
    }

    public ICommand OpenPdfCommand { get; private set; }

    public ViewFile(ModelImpression modelImpression, string name, string run)
    {
        _modelImpression = modelImpression;
        Name = name;
        Run = run;

        OpenPdfCommand = new RelayCommand(_ => CanOpenPdf(), _ => OpenPdf());

        TranslationManager.Instance.LanguageChanged += LanguageChanged;
    }

    private void LanguageChanged(object sender, EventArgs e)
    {
        PropertyChanged(this, new PropertyChangedEventArgs("Status"));
    }

    private bool CanOpenPdf()
    {
        return Status == TranslationsEnum.StatusFinished.ToString();
    }

    private void OpenPdf()
    {
        string pdfDir = _modelImpression.PdfDir;
        string filePath = Path.Combine(pdfDir, Name);

        filePath = Path.ChangeExtension(filePath, "pdf");

        if (File.Exists(filePath))
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = filePath,
                UseShellExecute = true,
            });
        }
    }
}