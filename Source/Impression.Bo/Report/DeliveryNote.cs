// (c) Copyright 2025 Swiss Post Ltd.

using System.Collections.Generic;

namespace Impression.Bo.Report;

public class DeliveryNote
{
    public bool Debug { get; set; } = false;
    public string Header { get; set; } = string.Empty;
    public string LogoPath { get; set; } = string.Empty;
    public string BallotStartText { get; set; } = string.Empty;
    public string BallotStartDateText { get; set; } = string.Empty;
    public int TotalTestElectors { get; set; } = 0;
    public int TotalProductionElectors { get; set; } = 0;
    public int TotalElectors { get; set; } = 0;
    public string Complement { get; set; } = string.Empty;
    public string FileDate { get; set; } = null;
    public string DeliveredGroups { get; set; } = string.Empty;
    public List<Group> Groups { get; set; } = [];
}
