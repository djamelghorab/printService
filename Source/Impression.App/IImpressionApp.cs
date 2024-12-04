using Impression.Enums;
using System;
using System.Globalization;

namespace Impression.App;

public interface IImpressionApp
{
    string PdfDir { get; }
    string Title { get; }
    CultureInfo Language { get; }
    event Action<int> QueueEvent;
    event Action<string, FileStateEnum> Progress;
    event Action<ApplicationStateEnum> Running;
    //ErrorCode, Titre, Explication, Detail
    event Action<ErrorEnum, string, string, string> ErrorEvent;
    event Action<WarningEnum, string, string, string> WarningEvent;
    event Action<bool> IntegrityValidationEvent;
    void Start();
    void Stop();
    void ListElecteurFiles();
}
