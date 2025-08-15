// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Enums;
using Impression.UI.Model;
using Impression.UI.Resources.Localization;
using Impression.UI.Translation;
using Impression.UI.View;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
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
    private string _ribbonButtonDescription;

    private int _widthTabItem;

    private LayoutTypeDisplay _selectedLayoutType;
    private string _visibilityLayoutType;

    public bool Run
    {
        get => _run;
        set
        {
            _run = value;
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(Run)));
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(LayoutTypeSelectionEnabled)));
        }
    }

    public int Queue
    {
        get => _queue;
        set
        {
            _queue = value;
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(Queue)));
        }
    }

    public string MessageState
    {
        get => _messageState;
        set
        {
            _messageState = value;
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(MessageState)));
        }
    }

    public string VisibilityInitBar
    {
        get => _visibilityInitBar;
        set
        {
            _visibilityInitBar = value;
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(VisibilityInitBar)));
        }
    }

    public string VisibilityProgressBar
    {
        get => _visibilityProgressBar;
        set
        {
            _visibilityProgressBar = value;
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(VisibilityProgressBar)));
        }
    }

    public string VisibilityFinishBar
    {
        get => _visibilityFinishBar;
        set
        {
            _visibilityFinishBar = value;
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(VisibilityFinishBar)));
        }
    }

    public string Debug
    {
        get => _debug;
        set
        {
            _debug = value;
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(Debug)));
        }
    }

    public ObservableCollection<ViewFile> Files { get; }

    public ObservableCollection<ViewError> Errors { get; }

    public ObservableCollection<ViewWarning> Warnings { get; }

    public static ObservableCollection<ViewError> ErrorsOnlyForDesign { get; } = [
        new() {
            ErrorEnum = Error.ErrorsOnlyForDesign.ToString(),
            Description = @"Vérifiez l'installation de la police OB______.TTF se trouvant à l'emplacement C:\Impression\Fonts.",
            Message = "Le fichier PS généré ne contient pas de code OMR",
            Detail = "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Cras finibus accumsan vehicula. Nam iaculis suscipit sapien vitae blandit. Nam consequat, enim vel lacinia euismod, metus est luctus est, a ultrices libero est sed nibh."
        },

        new() {
            ErrorEnum = Error.ErrorsOnlyForDesign.ToString(),
            Description = @"Vérifiez l'installation de la police OB______.TTF se trouvant à l'emplacement C:\Impression\Fonts.",
            Message = "Le fichier PS généré ne contient pas de code OMR",
            Detail = "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Cras finibus accumsan vehicula. Nam iaculis suscipit sapien vitae blandit. Nam consequat, enim vel lacinia euismod, metus est luctus est, a ultrices libero est sed nibh."
        }
    ];

    public int NbErrors
    {
        get => _nbErrors;
        set
        {
            _nbErrors = value;
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(NbErrors)));
        }
    }

    public int NbWarnings
    {
        get => _nbWarnings;
        set
        {
            _nbWarnings = value;
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(NbWarnings)));
        }
    }

    public Visibility StartButtonVisibility
    {
        get => _startButtonVisibility;
        set
        {
            _startButtonVisibility = value;
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(StartButtonVisibility)));
        }
    }

    public Visibility StopButtonVisibility
    {
        get => _stopButtonVisibility;
        set
        {
            _stopButtonVisibility = value;
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(StopButtonVisibility)));
        }
    }

    public Visibility ClearButtonVisibility
    {
        get => _clearButtonVisibility;
        set
        {
            _clearButtonVisibility = value;
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(ClearButtonVisibility)));
        }
    }

    public string RibbonButtonDescription
    {
        get => _ribbonButtonDescription;
        set
        {
            _ribbonButtonDescription = value;
            PropertyChanged(this, new PropertyChangedEventArgs("RubanButtonDescription"));
        }
    }

    public int WidthTabItem
    {
        get => _widthTabItem;
        set
        {
            _widthTabItem = value;
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(WidthTabItem)));
        }
    }

    public LayoutTypeDisplay SelectedLayoutType
    {
        get => _selectedLayoutType;
        set
        {
            if (_selectedLayoutType != value)
            {
                _selectedLayoutType = value;
                PropertyChanged(this, new PropertyChangedEventArgs(nameof(SelectedLayoutType)));
                _modelImpression.ChangeLayoutType(_selectedLayoutType.Type);
            }
        }
    }

    public string VisibilityLayoutType
    {
        get => _visibilityLayoutType;
        set
        {
            _visibilityLayoutType = value;
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(VisibilityLayoutType)));
        }
    }

    public bool LayoutTypeSelectionEnabled => !_run;

    public ICollectionView Languages { get; private set; }
    public ObservableCollection<LayoutTypeDisplay> LayoutTypes { get; private set; }

    public ViewMain()
    {
        Files = [];
        Errors = [];
        Warnings = [];

        _modelImpression = new ModelImpression(this);

        // Instantiate the translation provider
        TranslationManager.Instance.TranslationProvider = new ResxTranslationProvider("Impression.UI.Resources.Localization.Translations", Assembly.GetExecutingAssembly());
        // Get all available languages
        Languages = CollectionViewSource.GetDefaultView(TranslationManager.Instance.Languages);
        // Get the starting language (system language)
        TranslationManager.Instance.CurrentLanguage = _modelImpression.Language;
        Languages.MoveCurrentTo(_modelImpression.Language);
        Languages.CurrentChanged += (s, e) => TranslationManager.Instance.CurrentLanguage = (CultureInfo)Languages.CurrentItem;
        TranslationManager.Instance.LanguageChanged += LanguageChanged;

        LayoutTypes =
        [
            new() { Type = LayoutType.SwissAbroad, NativeName = TranslationManager.Instance.Translate("LayoutTypeSwissAbroad") },
            new() { Type = LayoutType.SwissResident, NativeName = TranslationManager.Instance.Translate("LayoutTypeSwissResident") }
        ];

        _selectedLayoutType = LayoutTypes.FirstOrDefault(x => x.Type == _modelImpression.LayoutType);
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
            // We retrieve the width of the ScrollBar only if it is visible
            // If the ScrollBar is not visible, its width is not zero!
            scrollBarWidth = (int)SystemParameters.ScrollWidth;
        }

        _modelImpression.ResizeWidthTabItem(widthSpaceWrapPanelWithMargin);

        _modelImpression.ResizeFileItems(
            widthSpaceWrapPanelWithMargin,
            (int)e.NewSize.Width,
            scrollBarWidth);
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
        RibbonButtonDescription = Translations.ActionStartImpression.ToString();
    }

    public void MouseEnterStop()
    {
        RibbonButtonDescription = Translations.ActionStopImpression.ToString();
    }

    public void MouseEnterClear()
    {
        RibbonButtonDescription = Translations.ActionClearImpression.ToString();
    }

    private void LanguageChanged(object sender, System.EventArgs e)
    {
        UpdateLayoutTypesTranslation();
        PropertyChanged(this, new PropertyChangedEventArgs(nameof(MessageState)));
        PropertyChanged(this, new PropertyChangedEventArgs("RubanButtonDescription"));
    }

    private void UpdateLayoutTypesTranslation()
    {
        foreach (var item in LayoutTypes)
        {
            switch (item.Type)
            {
                case LayoutType.AllPurpose:
                    item.NativeName = TranslationManager.Instance.Translate("LayoutTypeAllPurpose");
                    break;
                case LayoutType.SwissAbroad:
                    item.NativeName = TranslationManager.Instance.Translate("LayoutTypeSwissAbroad");
                    break;
                case LayoutType.SwissResident:
                    item.NativeName = TranslationManager.Instance.Translate("LayoutTypeSwissResident");
                    break;
            }
        }

        PropertyChanged(this, new PropertyChangedEventArgs(nameof(LayoutTypes)));
        PropertyChanged(this, new PropertyChangedEventArgs(nameof(SelectedLayoutType)));
    }
}