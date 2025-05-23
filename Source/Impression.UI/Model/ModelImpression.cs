// (c) Copyright 2025 Swiss Post Ltd.

using Impression.App;
using Impression.Enums;
using Impression.UI.Resources.Localization;
using Impression.UI.ViewModel;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows;

namespace Impression.UI.Model;

public class ModelImpression
{
    private readonly ViewMain _viewMain;
    private readonly IVcpsApp _vcpsApp;
    public string PdfDir { get; set; }
    public string Title => _vcpsApp.Title;
    public CultureInfo Language => _vcpsApp.Language;

    public ModelImpression(ViewMain view)
    {
        _viewMain = view;

        var host = DependencyInjection.CreateHost();
        _vcpsApp = host.Services.GetRequiredService<IVcpsApp>();

        var attacherEvent = host.Services.GetRequiredService<VcpsAttacherEvent>();
        attacherEvent.AttachEvent(_vcpsApp);

        PdfDir = _vcpsApp.PdfDir;

        Subscribe();

        InitOrClearViewMain(true);
    }

    private void InitOrClearViewMain(bool init)
    {
        _viewMain.Run = true;
        _viewMain.Files.Clear();
        _viewMain.Errors.Clear();
        _viewMain.NbErrors = 0;
        _viewMain.Warnings.Clear();
        _viewMain.NbWarnings = 0;

        _viewMain.StartButtonVisibility = init ? Visibility.Hidden : Visibility.Visible;
        _viewMain.StopButtonVisibility = Visibility.Hidden;
        _viewMain.ClearButtonVisibility = Visibility.Hidden;

        _viewMain.Debug = string.Empty;
        _viewMain.Queue = 0;

        _viewMain.Run = true;

        _viewMain.MessageState = Translations.MessageWaiting.ToString();

        _viewMain.VisibilityInitBar = Visibility.Visible.ToString();
        _viewMain.VisibilityProgressBar = Visibility.Hidden.ToString();
        _viewMain.VisibilityFinishBar = Visibility.Hidden.ToString();

        _vcpsApp.Stop();
        _vcpsApp.ListEvotingConfigFiles();
    }

    private void Subscribe()
    {
        _vcpsApp.QueueEvent += QueueChanged;
        _vcpsApp.Progress += FileStateChanged;
        _vcpsApp.Running += ApplicationStateChanged;
        _vcpsApp.ErrorEvent += Error;
        _vcpsApp.WarningEvent += Warning;
        _vcpsApp.IntegrityValidationEvent += IntegrityValidation;
    }

    public void Start()
    {
        _viewMain.StartButtonVisibility = Visibility.Hidden;
        _viewMain.StopButtonVisibility = Visibility.Visible;
        _viewMain.ClearButtonVisibility = Visibility.Hidden;

        _vcpsApp.Start();
    }

    public void Stop()
    {
        _viewMain.StartButtonVisibility = Visibility.Visible;
        _viewMain.StopButtonVisibility = Visibility.Hidden;
        _viewMain.ClearButtonVisibility = Visibility.Visible;

        _viewMain.Run = false;

        _viewMain.MessageState = Translations.MessageImpressionStopped.ToString();

        _viewMain.VisibilityInitBar = Visibility.Visible.ToString();
        _viewMain.VisibilityProgressBar = Visibility.Hidden.ToString();
        _viewMain.VisibilityFinishBar = Visibility.Hidden.ToString();

        _vcpsApp.Stop();
    }

    public void Clear()
    {
        InitOrClearViewMain(false);
    }

    public void QueueChanged(int value)
    {
        _viewMain.Queue = value;
    }

    public void FileStateChanged(string fileIdWithPath, FileState state)
    {
        string fileId = Path.GetFileNameWithoutExtension(fileIdWithPath);

        _viewMain.Debug += string.Format("Files : {0} : {1}", fileId, state);

        foreach (var file in _viewMain.Files)
        {
            if (file.Name == fileId)
            {
                SetStatusViewFile(file, state);
                SetBackgroundViewFile(file, state);

                if (state == FileState.Finished)
                {
                    file.Run = state.ToString();
                    return;
                }
                return;
            }
        }

        InitViewFile(fileId, state);
    }

    public void ApplicationStateChanged(ApplicationState applicationState)
    {
        switch (applicationState)
        {
            case ApplicationState.Running:
                ImpressionIsRunning();
                break;
            case ApplicationState.Finished:
                ImpressionFinished();
                break;
            case ApplicationState.Stopped:
                ImpressionStopped();
                break;
        }
    }

    private void Error(Error error, string message, string description, string detail)
    {
        string errorEnumToString = error.ToString();

        var newViewError = new ViewError(errorEnumToString, message, description, detail);

        Application.Current.Dispatcher.Invoke(delegate
        {
            int newCounter = 1;

            if (IndexToRemoveIfExists(error, out int index))
            {
                var oldViewError = _viewMain.Errors[index];

                int oldCounter = oldViewError.Counter;
                newCounter = oldCounter + 1;

                _viewMain.Errors.RemoveAt(index);
            }

            newViewError.Counter = newCounter;
            _viewMain.Errors.Add(newViewError);
        });

        _viewMain.NbErrors++;
    }

    private void Warning(Warning warning, string message, string description, string detail)
    {
        string sWarning = warning.ToString();

        var newViewWarning = new ViewWarning(sWarning, message, description, detail);

        Application.Current.Dispatcher.Invoke(delegate
        {
            int newCounter = 1;

            if (IndexToRemoveIfExists(warning, out int index))
            {
                var oldViewWarning = _viewMain.Warnings[index];

                int oldCounter = oldViewWarning.Counter;
                newCounter = oldCounter + 1;

                _viewMain.Warnings.RemoveAt(index);
            }

            newViewWarning.Counter = newCounter;
            _viewMain.Warnings.Add(newViewWarning);
        });

        _viewMain.NbWarnings++;
    }

    private void IntegrityValidation(bool integrityVerified, bool ignoreDependencyIntegrity)
    {
        Application.Current.Dispatcher.Invoke(delegate
        {
            if (integrityVerified)
            {
                _viewMain.StartButtonVisibility = Visibility.Visible;
                _viewMain.MessageState = Translations.MessageIntegrityVerified.ToString();
            }
            else
            {
                _viewMain.StartButtonVisibility = ignoreDependencyIntegrity ? Visibility.Visible : _viewMain.StartButtonVisibility;
                _viewMain.MessageState = Translations.MessageIntegrityNotVerified.ToString();
            }
        });
    }

    private bool IndexToRemoveIfExists(Error errorToSearch, out int firstOccurence)
    {
        int i = 0;
        firstOccurence = i;

        foreach (var error in _viewMain.Errors)
        {
            if (error.ErrorEnum == errorToSearch.ToString())
            {
                firstOccurence = i;
                return true;
            }

            i++;
        }

        return false;
    }

    private bool IndexToRemoveIfExists(Warning warningToSearch, out int firstOccurence)
    {
        int i = 0;
        firstOccurence = i;

        foreach (var warning in _viewMain.Warnings)
        {
            if (warning.WarningEnum == warningToSearch.ToString())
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
        _viewMain.Debug = string.Format("Application : {0}", ApplicationState.Running);
        _viewMain.MessageState = Translations.MessageImpressionRunning.ToString();

        _viewMain.VisibilityInitBar = Visibility.Hidden.ToString();
        _viewMain.VisibilityProgressBar = Visibility.Visible.ToString();
        _viewMain.VisibilityFinishBar = Visibility.Hidden.ToString();
    }

    private void ImpressionFinished()
    {
        _viewMain.StartButtonVisibility = Visibility.Visible;
        _viewMain.StopButtonVisibility = Visibility.Hidden;
        _viewMain.ClearButtonVisibility = Visibility.Visible;

        _viewMain.Run = false;
        _viewMain.Debug = string.Format("Application : {0}", ApplicationState.Finished);
        _viewMain.MessageState = Translations.MessageImpressionFinished.ToString();

        _viewMain.VisibilityInitBar = Visibility.Hidden.ToString();
        _viewMain.VisibilityProgressBar = Visibility.Hidden.ToString();
        _viewMain.VisibilityFinishBar = Visibility.Visible.ToString();
    }

    private void ImpressionStopped()
    {
        _viewMain.StartButtonVisibility = Visibility.Visible;
        _viewMain.StopButtonVisibility = Visibility.Hidden;
        _viewMain.ClearButtonVisibility = Visibility.Visible;

        _viewMain.Run = false;
        _viewMain.Debug = string.Format("Application : {0}", ApplicationState.Stopped);
        _viewMain.MessageState = Translations.MessageImpressionStopped.ToString();

        _viewMain.VisibilityInitBar = Visibility.Visible.ToString();
        _viewMain.VisibilityProgressBar = Visibility.Hidden.ToString();
        _viewMain.VisibilityFinishBar = Visibility.Hidden.ToString();
    }

    private void InitViewFile(string fileId, FileState fileState)
    {
        var viewFile = new ViewFile(this, fileId, fileState.ToString());
        SetStatusViewFile(viewFile, fileState);
        SetBackgroundViewFile(viewFile, fileState);
        Application.Current.Dispatcher.Invoke(delegate
        {
            _viewMain.Files.Add(viewFile);
        });
    }

    private void SetStatusViewFile(ViewFile viewFile, FileState fileState)
    {
        string defaultStatus = Translations.StatusWaiting.ToString();
        var statusDic = new Dictionary<FileState, string> {
            { FileState.Waiting, Translations.StatusWaiting.ToString() },
            { FileState.Started, Translations.StatusStarted.ToString() },
            { FileState.Stopped, Translations.StatusStopped.ToString() },
            { FileState.Read, Translations.StatusRead.ToString() },
            { FileState.Transformed, Translations.StatusTransformed.ToString() },
            { FileState.Rendered, Translations.StatusRendered.ToString() },
            { FileState.PdfRendered, Translations.StatusPdfRendered.ToString() },
            { FileState.PsSigned, Translations.StatusPsSigned.ToString() },
            { FileState.PdfSigned, Translations.StatusPdfSigned.ToString() },
            { FileState.PsZipped, Translations.StatusPsZipped.ToString() },
            { FileState.PdfZipped, Translations.StatusPdfZipped.ToString() },
            { FileState.PsCrypted, Translations.StatusPsCrypted.ToString() },
            { FileState.PdfCrypted, Translations.StatusPdfCrypted.ToString() },
            { FileState.Finished, Translations.StatusFinished.ToString() },
            { FileState.Empty, Translations.StatusEmpty.ToString() },
        };

        string status = defaultStatus;
        if (statusDic.TryGetValue(fileState, out string value))
        {
            status = value;
        }

        viewFile.Status = status;
    }

    private void SetBackgroundViewFile(ViewFile viewFile, FileState fileState)
    {
        string paleBlueColor = "#99D9EA";
        string paleOrangeColor = "#FFC59D";
        string lightGrayColor = "LightGray";

        var colors = new Dictionary<FileState, string> {
            { FileState.Waiting, lightGrayColor },
            { FileState.Started, paleOrangeColor },
            { FileState.Stopped, lightGrayColor },
            { FileState.Read, paleOrangeColor },
            { FileState.Transformed, paleOrangeColor },
            { FileState.Rendered, paleOrangeColor },
            { FileState.PdfRendered, paleOrangeColor },
            { FileState.PsSigned, paleOrangeColor },
            { FileState.PdfSigned, paleOrangeColor },
            { FileState.PsZipped, paleOrangeColor },
            { FileState.PdfZipped, paleOrangeColor },
            { FileState.PsCrypted, paleOrangeColor },
            { FileState.PdfCrypted, paleOrangeColor },
            { FileState.Finished, paleBlueColor },
            { FileState.Empty, paleBlueColor },
        };

        string color = paleBlueColor;
        if (colors.TryGetValue(fileState, out string value))
        {
            color = value;
        }

        viewFile.Background = color;
    }

    public void ResizeWidthTabItem(int widthTabItem)
    {
        _viewMain.WidthTabItem = widthTabItem;
    }

    public void ResizeFileItems(int widthSpaceWrapPanelWithMargin, int windowSizeWidth, int scrollBarWidth)
    {
        // -70 to remove the margins
        int widthSpaceWrapPanel = widthSpaceWrapPanelWithMargin - scrollBarWidth - 60;

        if (windowSizeWidth <= 1366)
        {
            // Small -> a single column
            ViewFile.Width = (widthSpaceWrapPanel - 10) / 1;
            ViewFile.Height = 100;
        }
        else if (windowSizeWidth >= 2400)
        {
            // Large -> two columns
            ViewFile.Width = (widthSpaceWrapPanel - 30) / 3;
            ViewFile.Height = 100;
        }
        else
        {
            // Medium -> two columns
            ViewFile.Width = (widthSpaceWrapPanel - 20) / 2;
            ViewFile.Height = 100;
        }
    }
}