// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.Supervisor;
using Impression.Enums;
using System;
using System.Collections.Concurrent;
using System.Linq;

namespace Impression.Business.Utils;

public class ProgressManager
{
    private readonly ConcurrentDictionary<string, InputFileIdentifierState> _filesInProgress;

    public event Action<string, FileState> Progress = delegate { };
    public event Action<ApplicationState> Running = delegate { };

    public ProgressManager()
    {
        _filesInProgress = new ConcurrentDictionary<string, InputFileIdentifierState>();
    }

    public void FileProgress(string id, InputFileIdentifierState inputFileIdentifierState)
    {
        _filesInProgress[id] = inputFileIdentifierState;

        var fileState = (FileState)(int)inputFileIdentifierState;

        Progress(id, fileState);

        if (_filesInProgress.Any(file => file.Value == InputFileIdentifierState.Stopped))
        {
            Running(ApplicationState.Stopped);
            return;
        }

        if (_filesInProgress.Any(file => file.Value != InputFileIdentifierState.Finished
                                        && file.Value != InputFileIdentifierState.Empty))
        {
            Running(ApplicationState.Running);
            return;
        }

        Running(ApplicationState.Finished);
    }
}
