// (c) Copyright 2025 Swiss Post Ltd.

using System.Collections.Generic;

namespace Impression.Bo.Report;

public class DeliveryNote
{
    public bool Debug { get; set; } = false;
    public string Header { get; set; } = string.Empty;
    public string LogoPath { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string SubTitle { get; set; } = string.Empty;
    public string BallotStartText { get; set; } = string.Empty;
    public string BallotStartDateText { get; set; } = string.Empty;
    public int TotalTestElectors { get; set; } = 0;
    public int TotalProductionElectors { get; set; } = 0;
    public int TotalElectors { get; set; } = 0;
    public string Description { get; set; } = string.Empty;
    public string Complement { get; set; } = string.Empty;
    public string TotalTestElectorsLabel { get; set; }
    public string TotalProductionElectorsLabel { get; set; }
    public string TotalElectorsLabel { get; set; }
    public string FileDate { get; set; } = string.Empty;
    public string DeliveredGroups { get; set; } = string.Empty;
    public List<Group> Groups { get; set; } = [];
    public string Signature { get; set; } = string.Empty;
    public string Process { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string DateSignature { get; set; } = string.Empty;
    public string PrintingCenter { get; set; } = string.Empty;
}
