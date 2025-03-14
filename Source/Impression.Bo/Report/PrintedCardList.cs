// (c) Copyright 2025 Swiss Post Ltd.

using System.Collections.Generic;

namespace Impression.Bo.Report;

public class PrintedCardList
{
    public bool Debug { get; set; } = false;
    public string ListHeaderLabel { get; set; } = string.Empty;
    public string SwissAbroadLabel { get; set; } = string.Empty;
    public string PageLabel { get; set; } = string.Empty;
    public string OfLabel { get; set; } = string.Empty;
    public string IdentifierNumberLabel { get; set; } = string.Empty;
    public string ElectorLabel { get; set; } = string.Empty;
    public List<Elector> Electors { get; set; } = [];
}
