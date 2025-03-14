// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Contest;
using Impression.Bo.EvotingConfig.Register;
using Impression.Bo.Report;
using Impression.Business.Utils.Ext;
using Impression.CantonConfiguration.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Impression.Business.Report;

public class ReportMerger
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ReportMerger));

    private const string TestFileNamingConvention = "test_control";
    private readonly IReportMergerConfig _reportMergerConfig;
    private readonly bool _isDebug;

    public ReportMerger(IReportMergerConfig reportMergerConfig, bool isDebug)
    {
        _reportMergerConfig = reportMergerConfig;
        _isDebug = isDebug;
    }

    public void Merge(ReportLayout report)
    {
        Logger.Debug("Merge [Report with config : {0}]", _reportMergerConfig.ReportTitle);

        report.DeliveryNote.Debug = _isDebug;
        report.PrintedCardList.Debug = _isDebug;

        report.DeliveryNote.LogoPath = _reportMergerConfig.ReportLogo.FopPath();
        report.DeliveryNote.Header = _reportMergerConfig.ReportHeader;
        report.DeliveryNote.Title = _reportMergerConfig.ReportTitle;
        report.DeliveryNote.SubTitle = _reportMergerConfig.ReportSubTitle;
        report.DeliveryNote.BallotStartText = _reportMergerConfig.ReportBallotStartText;
        report.DeliveryNote.Description = _reportMergerConfig.ReportDescription;
        report.DeliveryNote.Complement = _reportMergerConfig.ReportComplement;
        report.DeliveryNote.TotalTestElectorsLabel = _reportMergerConfig.ReportTotalTestElectors;
        report.DeliveryNote.TotalProductionElectorsLabel = _reportMergerConfig.ReportTotalProductionElectors;
        report.DeliveryNote.TotalElectorsLabel = _reportMergerConfig.ReportTotalElectors;
        report.DeliveryNote.DeliveredGroups = _reportMergerConfig.ReportDeliveredGroups;
        report.DeliveryNote.Signature = _reportMergerConfig.ReportSignature;
        report.DeliveryNote.Process = _reportMergerConfig.ReportProcess;
        report.DeliveryNote.Name = _reportMergerConfig.ReportName;
        report.DeliveryNote.DateSignature = _reportMergerConfig.ReportDateSignature;
        report.DeliveryNote.PrintingCenter = _reportMergerConfig.ReportPrintingCenter;
        report.PrintedCardList.ListHeaderLabel = _reportMergerConfig.ReportHeaderList;
        report.PrintedCardList.SwissAbroadLabel = _reportMergerConfig.ReportSwissAbroad;
        report.PrintedCardList.PageLabel = _reportMergerConfig.ReportPageLocalized;
        report.PrintedCardList.OfLabel = _reportMergerConfig.ReportOfLocalized;
        report.PrintedCardList.IdentifierNumberLabel = _reportMergerConfig.ReportVoterIdentificationColumn;
        report.PrintedCardList.ElectorLabel = _reportMergerConfig.ReportElectorColumn;
    }

    public void Merge(ReportLayout report, ContestBo contest)
    {
        Logger.Debug("Merge [Report with ballot : {0}]", _reportMergerConfig.ReportTitle);

        report.DeliveryNote.BallotStartDateText = contest.Date.ToString("dd.MM.yyyy");
        report.DeliveryNote.BallotStartText = string.Format(report.DeliveryNote.BallotStartText, report.DeliveryNote.BallotStartDateText);
    }

    public void Merge(ReportLayout report, IEnumerable<VoterBo> voters)
    {
        Logger.Debug("Merge [Report with voters : {0}]", _reportMergerConfig.ReportTitle);

        UpdateFileDate(report, voters);
        UpdateComplement(report);

        foreach (var voter in voters)
        {
            AddVoter(report, voter);
            UpdateGroup(report, voter);
        }

        UpdateDescription(report);
    }

    private void UpdateFileDate(ReportLayout report, IEnumerable<VoterBo> voters)
    {
        if (report.DeliveryNote.FileDate != "")
        {
            return;
        }

        if (!voters.Any())
        {
            return;
        }

        report.DeliveryNote.FileDate = voters.First().Metadata.HeaderFileDate;
    }

    private void UpdateComplement(ReportLayout report)
    {
        report.DeliveryNote.Complement = string.Format(report.DeliveryNote.Complement, report.DeliveryNote.FileDate);
    }

    private void UpdateDescription(ReportLayout report)
    {
        report.DeliveryNote.Description = string.Format(report.DeliveryNote.Description, report.DeliveryNote.TotalElectors);
    }

    private void AddVoter(ReportLayout report, VoterBo voter)
    {
        var electorReport = CreateElector(voter);
        report.PrintedCardList.Electors.Add(electorReport);
        IncrementCounters(report, voter);
    }

    private void IncrementCounters(ReportLayout report, VoterBo voter)
    {
        string inputFileName = voter?.Metadata?.EvotingConfigFileName;

        if (inputFileName == null)
        {
            return;
        }

        // DIS files containing test_control are test files
        if (inputFileName.Contains(TestFileNamingConvention, StringComparison.InvariantCultureIgnoreCase))
        {
            report.DeliveryNote.TotalTestElectors += 1;
        }
        else
        {
            report.DeliveryNote.TotalProductionElectors += 1;
        }

        report.DeliveryNote.TotalElectors += 1;
    }

    private void UpdateGroup(ReportLayout report, VoterBo voter)
    {
        var metadata = voter.Metadata;

        string fileName = metadata.EvotingConfigFileName;

        if (!UpdateIfGroupExists(report, fileName))
        {
            AddGroupe(report, fileName);
        }
    }

    private void AddGroupe(ReportLayout report, string fileName)
    {
        var group = CreateGroup(fileName);

        if (report.DeliveryNote.Groups == null)
        {
            report.DeliveryNote.Groups = [];
        }

        report.DeliveryNote.Groups.Add(group);
    }

    private Elector CreateElector(VoterBo voter)
    {
        return new Elector
        {
            VoterIdentification = voter.VoterIdentification,
            LastNameFirstName = voter.ReportLastNameFirstName,
            AddressSpace2 = voter.AddressSpace2,
            AddressSpace3 = voter.AddressSpace3,
            AddressSpace4 = voter.AddressSpace4,
            AddressSpace5 = voter.AddressSpace5,
            AddressSpace6 = voter.AddressSpace6,
            AddressSpace7 = voter.AddressSpace7
        };
    }

    private Group CreateGroup(string fileName)
    {
        return new Group
        {
            EvotingConfigFileName = fileName,
            NumberOfElectors = 1,
        };
    }

    private bool UpdateIfGroupExists(ReportLayout report, string fileName)
    {
        foreach (var group in report.DeliveryNote.Groups)
        {
            if (fileName == group.EvotingConfigFileName)
            {
                group.NumberOfElectors += 1;
                return true;
            }
        }

        return false;
    }
}
