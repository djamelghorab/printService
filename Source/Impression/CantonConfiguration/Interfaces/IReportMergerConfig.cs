// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.CantonConfiguration.Interfaces;

public interface IReportMergerConfig
{
    string ReportLogo { get; }
    string ReportHeader { get; }
    string ReportTitle { get; }
    string ReportSubTitle { get; }
    string ReportBallotStartText { get; }
    string ReportDescription { get; }
    string ReportComplement { get; }
    string ReportTotalTestElectors { get; }
    string ReportTotalProductionElectors { get; }
    string ReportTotalElectors { get; }
    string ReportDeliveredGroups { get; }
    string ReportSignature { get; }
    string ReportProcess { get; }
    string ReportName { get; }
    string ReportDateSignature { get; }
    string ReportPrintingCenter { get; }
    string ReportHeaderList { get; }
    string ReportSwissAbroad { get; }
    string ReportPageLocalized { get; }
    string ReportOfLocalized { get; }
    string ReportVoterIdentificationColumn { get; }
    string ReportElectorColumn { get; }
}
