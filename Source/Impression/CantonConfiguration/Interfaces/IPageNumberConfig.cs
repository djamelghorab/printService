// (c) Copyright 2025 Swiss Post Ltd.

using System.Text.RegularExpressions;

namespace Impression.CantonConfiguration.Interfaces;

public interface IPageNumberConfig
{
    string PsPageNumberCapture1 { get; }
    string PsPageNumberCapture2 { get; }
    string PsPageNumberCapture3 { get; }
    Regex PsPageNumberCapture4 { get; }
    string PsPageNumberCapture5 { get; }
    Regex PsPageNumberCapture6 { get; }
    string PsPageNumberCapture7 { get; }
}