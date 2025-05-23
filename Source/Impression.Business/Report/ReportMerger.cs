// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Contest;
using Impression.Bo.EvotingConfig.Register;
using Impression.Bo.Report;
using Impression.Business.Utils.Ext;
using Impression.Configuration.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Impression.Business.Report;

public class ReportMerger
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ReportMerger));

    private const string TestFileNamingConvention = "test_control";
    private readonly IReportMergerConfig _reportMergerConfig;
    private readonly IImageMergerConfig _imageMergerConfig;
    private readonly bool _isDebug;

    public ReportMerger(IReportMergerConfig reportMergerConfig, IImageMergerConfig imageMergerConfig, bool isDebug)
    {
        _reportMergerConfig = reportMergerConfig;
        _imageMergerConfig = imageMergerConfig;
        _isDebug = isDebug;
    }

    public void Merge(ReportLayout report)
    {
        Logger.Debug("Merge report");

        report.DeliveryNote.Debug = _isDebug;
        report.PrintedCardList.Debug = _isDebug;

        report.DeliveryNote.LogoPath = _imageMergerConfig.ImageCanton.FopPath();
        report.DeliveryNote.BallotStartText = _reportMergerConfig.ReportBallotStartText;
        report.DeliveryNote.Complement = _reportMergerConfig.ReportComplement;
    }

    public void Merge(ReportLayout report, ContestBo contest)
    {
        Logger.Debug("Merge report with contest {0}]", contest.Date);

        report.DeliveryNote.BallotStartDateText = contest.Date.ToString("dd.MM.yyyy");
        report.DeliveryNote.BallotStartText = string.Format(report.DeliveryNote.BallotStartText, report.DeliveryNote.BallotStartDateText);
    }

    public void Merge(ReportLayout report, IEnumerable<VoterBo> voters)
    {
        Logger.Debug("Merge [Report with {0} voters", voters.Count());

        UpdateFileDate(report, voters);
        UpdateComplement(report);

        foreach (var voter in voters)
        {
            AddVoter(report, voter);
            UpdateGroup(report, voter);
        }
    }

    private void UpdateFileDate(ReportLayout report, IEnumerable<VoterBo> voters)
    {
        if (report.DeliveryNote.FileDate != null)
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

        // Input files containing test_control are test files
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

        string fileName = metadata.EvotingConfigFileName.Replace(".xml", ".pdf");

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
