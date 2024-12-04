using Impression.Enums;
using Impression.UI.Model;
using Impression.UI.Resources.Localization;
using Impression.UI.Translation;
using Impression.UI.View;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Windows;
using System.Windows.Data;

namespace Impression.UI.ViewModel;

public class ViewMain : INotifyPropertyChanged
{
    public string Title => _modelImpression.Title;

    public event PropertyChangedEventHandler PropertyChanged = delegate { };
    private readonly ModelImpression _modelImpression;

    private bool _run;
    private int _queue;
    private string _messageState;
    private string _visibilityInitBar;
    private string _visibilityProgressBar;
    private string _visibilityFinishBar;
    private string _debug = string.Empty;
    private int _nbErrors;
    private int _nbWarnings;

    private Visibility _startButtonVisibility;
    private Visibility _stopButtonVisibility;
    private Visibility _clearButtonVisibility;
    private string _rubanButtonDescription;

    private int _widthTabItem;

    public bool Run
    {
        get => _run;
        set
        {
            _run = value;
            PropertyChanged(this, new PropertyChangedEventArgs("Run"));
        }
    }

    public int Queue
    {
        get => _queue;
        set
        {
            _queue = value;
            PropertyChanged(this, new PropertyChangedEventArgs("Queue"));
        }
    }

    public string MessageState
    {
        get => _messageState;
        set
        {
            _messageState = value;
            PropertyChanged(this, new PropertyChangedEventArgs("MessageState"));
        }
    }

    public string VisibilityInitBar
    {
        get => _visibilityInitBar;
        set
        {
            _visibilityInitBar = value;
            PropertyChanged(this, new PropertyChangedEventArgs("VisibilityInitBar"));
        }
    }

    public string VisibilityProgressBar
    {
        get => _visibilityProgressBar;
        set
        {
            _visibilityProgressBar = value;
            PropertyChanged(this, new PropertyChangedEventArgs("VisibilityProgressBar"));
        }
    }

    public string VisibilityFinishBar
    {
        get => _visibilityFinishBar;
        set
        {
            _visibilityFinishBar = value;
            PropertyChanged(this, new PropertyChangedEventArgs("VisibilityFinishBar"));
        }
    }

    public string Debug
    {
        get => _debug;
        set
        {
            _debug = value;
            PropertyChanged(this, new PropertyChangedEventArgs("Debug"));
        }
    }

    public ObservableCollection<ViewFile> Files { get; }

    public ObservableCollection<ViewError> Errors { get; }

    public ObservableCollection<ViewWarning> Warnings { get; }

    public static ObservableCollection<ViewError> ErrorsOnlyForDesign { get; } = new ObservableCollection<ViewError>(){
        new ViewError{
            ErrorEnum = ErrorEnum.ErrorsOnlyForDesign.ToString(),
            Description = @"Vérifiez l'installation de la police OB______.TTF se trouvant à l'emplacement C:\Impression\Fonts.",
            Message = "Le fichier PS généré ne contient pas de code OMR",
            Detail = "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Cras finibus accumsan vehicula. Nam iaculis suscipit sapien vitae blandit. Nam consequat, enim vel lacinia euismod, metus est luctus est, a ultrices libero est sed nibh."
        },

        new ViewError{
            ErrorEnum = ErrorEnum.ErrorsOnlyForDesign.ToString(),
            Description = @"Vérifiez l'installation de la police OB______.TTF se trouvant à l'emplacement C:\Impression\Fonts.",
            Message = "Le fichier PS généré ne contient pas de code OMR",
            Detail = "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Cras finibus accumsan vehicula. Nam iaculis suscipit sapien vitae blandit. Nam consequat, enim vel lacinia euismod, metus est luctus est, a ultrices libero est sed nibh."
        }
    };

    public int NbErrors
    {
        get => _nbErrors;
        set
        {
            _nbErrors = value;
            PropertyChanged(this, new PropertyChangedEventArgs("NbErrors"));
        }
    }

    public int NbWarnings
    {
        get => _nbWarnings;
        set
        {
            _nbWarnings = value;
            PropertyChanged(this, new PropertyChangedEventArgs("NbWarnings"));
        }
    }

    public Visibility StartButtonVisibility
    {
        get => _startButtonVisibility;
        set
        {
            _startButtonVisibility = value;
            PropertyChanged(this, new PropertyChangedEventArgs("StartButtonVisibility"));
        }
    }

    public Visibility StopButtonVisibility
    {
        get => _stopButtonVisibility;
        set
        {
            _stopButtonVisibility = value;
            PropertyChanged(this, new PropertyChangedEventArgs("StopButtonVisibility"));
        }
    }

    public Visibility ClearButtonVisibility
    {
        get => _clearButtonVisibility;
        set
        {
            _clearButtonVisibility = value;
            PropertyChanged(this, new PropertyChangedEventArgs("ClearButtonVisibility"));
        }
    }

    public string RubanButtonDescription
    {
        get => _rubanButtonDescription;
        set
        {
            _rubanButtonDescription = value;
            PropertyChanged(this, new PropertyChangedEventArgs("RubanButtonDescription"));
        }
    }

    public int WidthTabItem
    {
        get => _widthTabItem;
        set
        {
            _widthTabItem = value;
            PropertyChanged(this, new PropertyChangedEventArgs("WidthTabItem"));
        }
    }

    public ICollectionView Languages { get; private set; }

    public ViewMain()
    {
        Files = new ObservableCollection<ViewFile>();
        Errors = new ObservableCollection<ViewError>();
        Warnings = new ObservableCollection<ViewWarning>();

        _modelImpression = new ModelImpression(this);

        // Instantiate the translation provider
        TranslationManager.Instance.TranslationProvider = new ResxTranslationProvider("Impression.UI.Resources.Localization.Translations", Assembly.GetExecutingAssembly());
        // Get all available languages
        Languages = CollectionViewSource.GetDefaultView(TranslationManager.Instance.Languages);
        // Get the starting language (system language)
        TranslationManager.Instance.CurrentLanguage = _modelImpression.Language;
        _ = Languages.MoveCurrentTo(_modelImpression.Language);
        // Event handlers
        Languages.CurrentChanged += (s, e) => TranslationManager.Instance.CurrentLanguage = (CultureInfo)Languages.CurrentItem;
        TranslationManager.Instance.LanguageChanged += LanguageChanged;
    }

    public void WindowSizeChanged(object sender, SizeChangedEventArgs e)
    {
        var mainWindow = (MainWindow)sender;

        int widthSpaceWrapPanelWithMargin = (int)mainWindow.
            _ruban.ActualWidth;

        int scrollBarWidth = 0;
        var visibility = mainWindow._detailFilesScrollViewer.
            ComputedVerticalScrollBarVisibility;
        if (visibility == Visibility.Visible)
        {
            //On récupère la largeur de la ScrollBar uniquement si elle est visible
            //Si la ScrollBar n'est pas visible, sa largeur n'est pas à zéro!
            scrollBarWidth = (int)SystemParameters.ScrollWidth;
        }

        _modelImpression.ResizeWidthTabItem(widthSpaceWrapPanelWithMargin);

        _modelImpression.ResizeFileItems(widthSpaceWrapPanelWithMargin,
            (int)e.NewSize.Width, (int)e.NewSize.Height, scrollBarWidth);
    }

    public void Start()
    {
        _modelImpression.Start();
    }

    public void Stop()
    {
        _modelImpression.Stop();
    }

    public void Clear()
    {
        _modelImpression.Clear();
    }

    public void MouseEnterStart()
    {
        RubanButtonDescription = TranslationsEnum.ActionStartImpression.ToString();
    }

    public void MouseEnterStop()
    {
        RubanButtonDescription = TranslationsEnum.ActionStopImpression.ToString();
    }

    public void MouseEnterClear()
    {
        RubanButtonDescription = TranslationsEnum.ActionClearImpression.ToString();
    }

    private void LanguageChanged(object sender, System.EventArgs e)
    {
        PropertyChanged(this, new PropertyChangedEventArgs("MessageState"));
        PropertyChanged(this, new PropertyChangedEventArgs("RubanButtonDescription"));
    }
}