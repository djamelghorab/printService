// (c) Copyright 2025 Swiss Post Ltd.

using Impression.App;
using Impression.Configuration;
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
    private IVcpsApp _vcpsApp;
    private ConfigurationEditor _configurationEditor;
    private VcpsAttacherEvent _vcpsAttacherEvent;
    private bool _integrityValidationSucceed = false;

    public string PdfDir { get; private set; }
    public string Title { get; private set; }
    public CultureInfo Language { get; private set; }
    public LayoutType LayoutType { get; private set; }
    public Canton Canton { get; private set; }

    public ModelImpression(ViewMain view)
    {
        _viewMain = view;
        LoadHost();
    }

    private void LoadHost()
    {
        var host = Impression.App.DependencyInjection.CreateHost();
        _vcpsApp = host.Services.GetRequiredService<IVcpsApp>();
        _configurationEditor = host.Services.GetRequiredService<ConfigurationEditor>();
        _vcpsAttacherEvent = host.Services.GetRequiredService<VcpsAttacherEvent>();
        _vcpsAttacherEvent.AttachEvents(_vcpsApp);

        PdfDir = _vcpsApp.PdfDir;
        Title = _vcpsApp.Title;
        Language = _vcpsApp.Language;
        LayoutType = _vcpsApp.LayoutType;
        Canton = _vcpsApp.Canton;

        Subscribe();
        InitOrClearViewMain();
    }

    public void ReloadHost()
    {
        _vcpsApp.Stop();
        _vcpsAttacherEvent.DetachEvents(_vcpsApp);
        Unsubscribe();
        LoadHost();
    }

    private void InitOrClearViewMain()
    {
        _viewMain.Run = false;
        _viewMain.Files.Clear();
        _viewMain.Errors.Clear();
        _viewMain.NbErrors = 0;
        _viewMain.Warnings.Clear();
        _viewMain.NbWarnings = 0;

        _viewMain.StartButtonVisibility = _integrityValidationSucceed ? Visibility.Visible : Visibility.Hidden;
        _viewMain.StopButtonVisibility = Visibility.Hidden;
        _viewMain.ClearButtonVisibility = Visibility.Hidden;

        _viewMain.Debug = string.Empty;
        _viewMain.Queue = 0;

        _viewMain.MessageState = Translations.MessageWaiting.ToString();

        _viewMain.VisibilityInitBar = Visibility.Visible.ToString();
        _viewMain.VisibilityProgressBar = Visibility.Hidden.ToString();
        _viewMain.VisibilityFinishBar = Visibility.Hidden.ToString();

        if (Canton == Canton.TG)
        {
            _viewMain.VisibilityLayoutType = Visibility.Visible.ToString();
        }
        else
        {
            _viewMain.VisibilityLayoutType = Visibility.Hidden.ToString();
        }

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

    private void Unsubscribe()
    {
        _vcpsApp.QueueEvent -= QueueChanged;
        _vcpsApp.Progress -= FileStateChanged;
        _vcpsApp.Running -= ApplicationStateChanged;
        _vcpsApp.ErrorEvent -= Error;
        _vcpsApp.WarningEvent -= Warning;
        _vcpsApp.IntegrityValidationEvent -= IntegrityValidation;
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
        _vcpsApp.Stop();
        InitOrClearViewMain();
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
                VcpsRunning();
                break;
            case ApplicationState.Finished:
                VcpsFinished();
                break;
            case ApplicationState.Stopped:
                VcpsStopped();
                break;
        }
    }

    public void ChangeLayoutType(LayoutType layoutType)
    {
        bool success = _configurationEditor.SetBaseCantonConfiguration(layoutType);

        if (success)
        {
            ReloadHost();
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
                _integrityValidationSucceed = true;
                _viewMain.StartButtonVisibility = Visibility.Visible;
                _viewMain.MessageState = Translations.MessageIntegrityVerified.ToString();
            }
            else
            {
                _integrityValidationSucceed = false;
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

    private void VcpsRunning()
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

    private void VcpsFinished()
    {
        _viewMain.StartButtonVisibility = Visibility.Hidden;
        _viewMain.StopButtonVisibility = Visibility.Hidden;
        _viewMain.ClearButtonVisibility = Visibility.Visible;

        _viewMain.Run = false;
        _viewMain.Debug = string.Format("Application : {0}", ApplicationState.Finished);
        _viewMain.MessageState = Translations.MessageImpressionFinished.ToString();

        _viewMain.VisibilityInitBar = Visibility.Hidden.ToString();
        _viewMain.VisibilityProgressBar = Visibility.Hidden.ToString();
        _viewMain.VisibilityFinishBar = Visibility.Visible.ToString();
    }

    private void VcpsStopped()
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
            { FileState.PdfSigned, Translations.StatusPdfSigned.ToString() },
            { FileState.PdfZipped, Translations.StatusPdfZipped.ToString() },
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
            { FileState.PdfSigned, paleOrangeColor },
            { FileState.PdfZipped, paleOrangeColor },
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