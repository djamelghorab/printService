using Impression.Business.Supervisor;
using Impression.Enums;
using System;
using System.Collections.Concurrent;

namespace Impression.Business.Utils;

public class ProgressManager
{
    private readonly ConcurrentDictionary<string, ElecteurDatIdentifierStateEnum> _filesInProgress;

    public event Action<string, FileStateEnum> Progress = delegate { };
    public event Action<ApplicationStateEnum> Running = delegate { };

    public ProgressManager()
    {
        _filesInProgress = new ConcurrentDictionary<string, ElecteurDatIdentifierStateEnum>();
    }

    public void FileProgress(string id, ElecteurDatIdentifierStateEnum state)
    {
        _filesInProgress[id] = state;

        var fileState = (FileStateEnum)(int)state;

        Progress(id, fileState);

        foreach (var file in _filesInProgress)
        {
            if (file.Value == ElecteurDatIdentifierStateEnum.Stopped)
            {
                Running(ApplicationStateEnum.Stopped);
                return;
            }
            if (file.Value != ElecteurDatIdentifierStateEnum.Finished
                && file.Value != ElecteurDatIdentifierStateEnum.Empty)
            {
                Running(ApplicationStateEnum.Running);
                return;
            }
        }

        Running(ApplicationStateEnum.Finished);
    }
}
