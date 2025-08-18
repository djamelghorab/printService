// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Enums;
using System;
using System.Globalization;

namespace Impression.App;

public interface IVcpsApp
{
    string PdfDir { get; }
    string Title { get; }
    CultureInfo Language { get; }
    LayoutType LayoutType { get; }
    Canton Canton { get; }
    event Action<int> QueueEvent;
    event Action<string, FileState> Progress;
    event Action<ApplicationState> Running;
    // ErrorCode, Title, Explanation, Detail
    event Action<Error, string, string, string> ErrorEvent;
    event Action<Warning, string, string, string> WarningEvent;
    event Action<bool, bool> IntegrityValidationEvent;
    void Start();
    void Stop();
    void ListEvotingConfigFiles();
}
