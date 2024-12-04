using Impression.App;
using Impression.Enums;
using Impression.UI.Resources.Localization;
using Impression.UI.ViewModel;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;

namespace Impression.UI.Model;

public class ModelImpression
{
    private readonly ViewMain _viewMain;
    private readonly IImpressionApp _applicationImpression;
    public string PdfDir { get; set; }
    public string Title => _applicationImpression.Title;
    public CultureInfo Language => _applicationImpression.Language;

    public ModelImpression(ViewMain view)
    {
        _viewMain = view;

        _applicationImpression = DependencyInjection.App.Services.GetRequiredService<IImpressionApp>();

        var impressionAttacherEvent = DependencyInjection.App.Services.GetRequiredService<ImpressionAttacherEvent>();
        impressionAttacherEvent.AttachEvent(_applicationImpression);

        PdfDir = _applicationImpression.PdfDir;

        Subscribe();

        InitOrClearViewMain();
    }

    private void InitOrClearViewMain()
    {
        _viewMain.Run = true;
        _viewMain.Files.Clear();
        _viewMain.Errors.Clear();
        _viewMain.NbErrors = 0;
        _viewMain.Warnings.Clear();
        _viewMain.NbWarnings = 0;

        _viewMain.StartButtonVisibility = Visibility.Visible;
        _viewMain.StopButtonVisibility = Visibility.Hidden;
        _viewMain.ClearButtonVisibility = Visibility.Hidden;

        _viewMain.Debug = string.Empty;
        _viewMain.Queue = 0;

        _viewMain.Run = true;

        _viewMain.MessageState = TranslationsEnum.MessageWaiting.ToString();

        _viewMain.VisibilityInitBar = "Visible";
        _viewMain.VisibilityProgressBar = "Hidden";
        _viewMain.VisibilityFinishBar = "Hidden";

        _applicationImpression.Stop();
        _applicationImpression.ListElecteurFiles();
    }

    private void Subscribe()
    {
        _applicationImpression.QueueEvent += QueueChanged;
        _applicationImpression.Progress += FileStateChanged;
        _applicationImpression.Running += ApplicationStateChanged;
        _applicationImpression.ErrorEvent += Error;
        _applicationImpression.WarningEvent += Warning;
        _applicationImpression.IntegrityValidationEvent += IntegrityValidation;
    }

    public void Start()
    {
        _viewMain.StartButtonVisibility = Visibility.Hidden;
        _viewMain.StopButtonVisibility = Visibility.Visible;
        _viewMain.ClearButtonVisibility = Visibility.Hidden;

        _applicationImpression.Start();
    }

    public void Stop()
    {
        _viewMain.StartButtonVisibility = Visibility.Visible;
        _viewMain.StopButtonVisibility = Visibility.Hidden;
        _viewMain.ClearButtonVisibility = Visibility.Visible;

        _viewMain.Run = false;

        _viewMain.MessageState = TranslationsEnum.MessageImpressionStopped.ToString();

        _viewMain.VisibilityInitBar = "Visible";
        _viewMain.VisibilityProgressBar = "Hidden";
        _viewMain.VisibilityFinishBar = "Hidden";

        _applicationImpression.Stop();
    }

    public void Clear()
    {
        InitOrClearViewMain();
    }

    public void QueueChanged(int value)
    {
        _viewMain.Queue = value;
    }

    public void FileStateChanged(string fileIdWithPath, FileStateEnum state)
    {
        string fileId = Path.GetFileNameWithoutExtension(fileIdWithPath);

        _viewMain.Debug += string.Format("Files : {0} : {1}", fileId, state);

        foreach (var file in _viewMain.Files)
        {
            if (file.Name == fileId)
            {
                SetStatusViewFile(file, state);
                SetBackgroundViewFile(file, state);

                if (state == FileStateEnum.Finished)
                {
                    file.Run = state.ToString();
                    return;
                }
                return;
            }
        }

        InitViewFile(fileId, state);
    }

    public void ApplicationStateChanged(ApplicationStateEnum state)
    {
        switch (state)
        {
            case ApplicationStateEnum.Running:
                ImpressionIsRunning();
                break;
            case ApplicationStateEnum.Finished:
                ImpressionFinished();
                break;
            case ApplicationStateEnum.Stopped:
                ImpressionStopped();
                break;
        }
    }

    private void Error(ErrorEnum errorEnum, string message, string description, string detail)
    {
        string errorEnumToString = errorEnum.ToString();

        var newViewError = new ViewError(errorEnumToString, message, description, detail);

        Application.Current.Dispatcher.Invoke(delegate
        {
            int newCounter = 1;

            if (IndexToRemoveIfExists(errorEnum, out int index))
            {
                var oldViewError = _viewMain.Errors.ElementAt(index);

                int oldCounter = oldViewError.Counter;
                newCounter = oldCounter + 1;

                _viewMain.Errors.RemoveAt(index);
            }

            newViewError.Counter = newCounter;
            _viewMain.Errors.Add(newViewError);
        });

        _viewMain.NbErrors++;
    }

    private void Warning(WarningEnum warningEnum, string message, string description, string detail)
    {
        string warningEnumToString = warningEnum.ToString();

        var newViewWarning = new ViewWarning(warningEnumToString, message, description, detail);

        Application.Current.Dispatcher.Invoke(delegate
        {
            int newCounter = 1;

            if (IndexToRemoveIfExists(warningEnum, out int index))
            {
                var oldViewWarning = _viewMain.Warnings.ElementAt(index);

                int oldCounter = oldViewWarning.Counter;
                newCounter = oldCounter + 1;

                _viewMain.Warnings.RemoveAt(index);
            }

            newViewWarning.Counter = newCounter;
            _viewMain.Warnings.Add(newViewWarning);
        });

        _viewMain.NbWarnings++;
    }

    private void IntegrityValidation(bool integrityVerified)
    {
        Application.Current.Dispatcher.Invoke(delegate
        {
            if (integrityVerified)
            {
                _viewMain.MessageState = TranslationsEnum.MessageIntegrityVerified.ToString();
            }
            else
            {
                _viewMain.MessageState = TranslationsEnum.MessageIntegrityNotVerified.ToString();
            }
        });
    }

    private bool IndexToRemoveIfExists(ErrorEnum errorEnumToSearch, out int firstOccurence)
    {
        int i = 0;
        firstOccurence = i;

        foreach (var error in _viewMain.Errors)
        {
            if (error.ErrorEnum == errorEnumToSearch.ToString())
            {
                firstOccurence = i;
                return true;
            }

            i++;
        }

        return false;
    }

    private bool IndexToRemoveIfExists(WarningEnum warningEnumToSearch, out int firstOccurence)
    {
        int i = 0;
        firstOccurence = i;

        foreach (var warning in _viewMain.Warnings)
        {
            if (warning.WarningEnum == warningEnumToSearch.ToString())
            {
                firstOccurence = i;
                return true;
            }

            i++;
        }

        return false;
    }

    private void ImpressionIsRunning()
    {
        _viewMain.StartButtonVisibility = Visibility.Hidden;
        _viewMain.StopButtonVisibility = Visibility.Visible;
        _viewMain.ClearButtonVisibility = Visibility.Hidden;

        _viewMain.Run = true;
        _viewMain.Debug = string.Format("Application : {0}", ApplicationStateEnum.Running);
        _viewMain.MessageState = TranslationsEnum.MessageImpressionRunning.ToString();

        _viewMain.VisibilityInitBar = "Hidden";
        _viewMain.VisibilityProgressBar = "Visible";
        _viewMain.VisibilityFinishBar = "Hidden";
    }

    private void ImpressionFinished()
    {
        //Pas sur que le start doit être visible
        _viewMain.StartButtonVisibility = Visibility.Visible;
        _viewMain.StopButtonVisibility = Visibility.Hidden;
        _viewMain.ClearButtonVisibility = Visibility.Visible;

        _viewMain.Run = false;
        _viewMain.Debug = string.Format("Application : {0}", ApplicationStateEnum.Finished);
        _viewMain.MessageState = TranslationsEnum.MessageImpressionFinished.ToString();

        _viewMain.VisibilityInitBar = "Hidden";
        _viewMain.VisibilityProgressBar = "Hidden";
        _viewMain.VisibilityFinishBar = "Visible";
    }

    private void ImpressionStopped()
    {
        _viewMain.StartButtonVisibility = Visibility.Visible;
        _viewMain.StopButtonVisibility = Visibility.Hidden;
        _viewMain.ClearButtonVisibility = Visibility.Visible;

        _viewMain.Run = false;
        _viewMain.Debug = string.Format("Application : {0}", ApplicationStateEnum.Stopped);
        _viewMain.MessageState = TranslationsEnum.MessageImpressionStopped.ToString();

        _viewMain.VisibilityInitBar = "Visible";
        _viewMain.VisibilityProgressBar = "Hidden";
        _viewMain.VisibilityFinishBar = "Hidden";
    }

    private void InitViewFile(string fileId, FileStateEnum state)
    {
        var viewFile = new ViewFile(this, fileId, state.ToString());
        SetStatusViewFile(viewFile, state);
        SetBackgroundViewFile(viewFile, state);
        Application.Current.Dispatcher.Invoke(delegate
        {
            _viewMain.Files.Add(viewFile);
        });
    }

    private void SetStatusViewFile(ViewFile viewFile, FileStateEnum state)
    {
        string defaultStatus = TranslationsEnum.StatusWaiting.ToString();
        var status = new Dictionary<FileStateEnum, string> {
            { FileStateEnum.Waiting, TranslationsEnum.StatusWaiting.ToString() },
            { FileStateEnum.Started, TranslationsEnum.StatusStarted.ToString() },
            { FileStateEnum.Stopped, TranslationsEnum.StatusStopped.ToString() },
            { FileStateEnum.Read, TranslationsEnum.StatusRead.ToString() },
            { FileStateEnum.Transformed, TranslationsEnum.StatusTransformed.ToString() },
            { FileStateEnum.Rendered, TranslationsEnum.StatusRendered.ToString() },
            { FileStateEnum.PdfRendered, TranslationsEnum.StatusPdfRendered.ToString() },
            { FileStateEnum.PsSigned, TranslationsEnum.StatusPsSigned.ToString() },
            { FileStateEnum.PdfSigned, TranslationsEnum.StatusPdfSigned.ToString() },
            { FileStateEnum.PsZipped, TranslationsEnum.StatusPsZipped.ToString() },
            { FileStateEnum.PdfZipped, TranslationsEnum.StatusPdfZipped.ToString() },
            { FileStateEnum.PsCrypted, TranslationsEnum.StatusPsCrypted.ToString() },
            { FileStateEnum.PdfCrypted, TranslationsEnum.StatusPdfCrypted.ToString() },
            { FileStateEnum.Finished, TranslationsEnum.StatusFinished.ToString() },
            { FileStateEnum.Empty, TranslationsEnum.StatusEmpty.ToString() },
        };

        string theStatus = defaultStatus;
        if (status.ContainsKey(state))
        {
            theStatus = status[state];
        }

        viewFile.Status = theStatus;
    }

    private void SetBackgroundViewFile(ViewFile viewFile, FileStateEnum state)
    {
        string defaultColor = "#99D9EA";
        var colors = new Dictionary<FileStateEnum, string> {
            { FileStateEnum.Waiting, "LightGray" },
            { FileStateEnum.Started, "#FFC59D" },
            { FileStateEnum.Stopped, "LightGray" },
            { FileStateEnum.Read, "#FFC59D" },
            { FileStateEnum.Transformed, "#FFC59D" },
            { FileStateEnum.Rendered, "#FFC59D" },
            { FileStateEnum.PdfRendered, "#FFC59D" },
            { FileStateEnum.PsSigned, "#FFC59D" },
            { FileStateEnum.PdfSigned, "#FFC59D" },
            { FileStateEnum.PsZipped, "#FFC59D" },
            { FileStateEnum.PdfZipped, "#FFC59D" },
            { FileStateEnum.PsCrypted, "#FFC59D" },
            { FileStateEnum.PdfCrypted, "#FFC59D" },
            { FileStateEnum.Finished, "#99D9EA" },
            { FileStateEnum.Empty, "#99D9EA" },
        };

        string color = defaultColor;
        if (colors.ContainsKey(state))
        {
            color = colors[state];
        }

        viewFile.Background = color;
    }

    public void ResizeWidthTabItem(int widthTabItem)
    {
        _viewMain.WidthTabItem = widthTabItem;
    }

    public void ResizeFileItems(int widthSpaceWrapPanelWithMargin, int windowSizeWidth, int windowSizeHeight, int scrollBarWidth)
    {
        //-70 pour enlever les marges
        int widthSpaceWrapPanel = widthSpaceWrapPanelWithMargin - scrollBarWidth - 60;

        if (windowSizeWidth <= 1366)
        {
            //Small -> une seule colonne
            ViewFile.Width = (widthSpaceWrapPanel - 10) / 1;
            ViewFile.Height = 100;
        }
        else if (windowSizeWidth >= 2400)
        {
            //Large -> trois colonnes
            ViewFile.Width = (widthSpaceWrapPanel - 30) / 3;
            ViewFile.Height = 100;
        }
        else
        {
            //Medium -> deux colonnes
            ViewFile.Width = (widthSpaceWrapPanel - 20) / 2;
            ViewFile.Height = 100;
        }
    }
}