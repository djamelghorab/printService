// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Register;
using Impression.Bo.VotingCard;
using Impression.Business.DataMatrixCode;
using Impression.Business.EvotingConfig.Contest;
using Impression.Business.EvotingConfig.Register;
using Impression.Business.EvotingPrint;
using Impression.Business.Image;
using Impression.Business.IndexRecord;
using Impression.Business.Municipalities;
using Impression.Business.Supervisor;
using Impression.Business.VotingCard;
using Impression.Engine.Data;
using Impression.Enums;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Text;
using System.Threading;
using System.Xml;

namespace Impression.Engine.Commands;

/// <summary>
/// Command that processes voter data, generates voting card XML files, and manages their completion.
/// </summary>
public class ProcessDataCommand : ICommand
{
    private static Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ProcessDataCommand));

    private readonly VotersMerger _votersMerger;
    private readonly ContestMerger _contestMerger;
    private readonly MunicipalityMerger _municipalityMerger;
    private readonly IImageMerger _imageMerger;
    private readonly VotingCardConfigMerger _votingCardConfigMerger;
    private readonly ContestValidator _contestValidator;
    private readonly CodeMerger _codeMerger;
    private readonly bool _useIndexRecord;
    private readonly IndexRecordMerger _indexRecordMerger;
    private readonly ConcurrentDictionary<string, Lazy<VotingCardWriter>> _cards = new();
    private readonly XmlWriterSettings _xmlWriterSettings;
    private readonly VotingCardXmlWriter _votingCardXmlWriter;
    private readonly string _destDir;
    private readonly IStateSupervisor _stateSupervisor;
    private readonly VcpsContext _vcpsContext;
    private readonly DynamicDataMatrixCodeWriter _dynamicDataMatrixCodeWriter;

    /// <summary>
    /// Initializes a new instance of the ProcessDataCommand class.
    /// </summary>
    public ProcessDataCommand(
        VotersMerger votersMerger,
        ContestMerger contestMerger,
        MunicipalityMerger municipalityMerger,
        IImageMerger imageMerger,
        VotingCardConfigMerger votingCardConfigMerger,
        ContestValidator contestValidator,
        CodeMerger codeMerger,
        bool useIndexRecord,
        IndexRecordMerger indexRecordMerger,
        VotingCardXmlWriter votingCardXmlWriter,
        XmlWriterSettings xmlWriterSettings,
        string destDir,
        IStateSupervisor stateSupervisor,
        VcpsContext vcpsContext,
        DynamicDataMatrixCodeWriter dynamicDataMatrixCodeWriter)
    {
        _votersMerger = votersMerger;
        _contestMerger = contestMerger;
        _municipalityMerger = municipalityMerger;
        _imageMerger = imageMerger;
        _votingCardConfigMerger = votingCardConfigMerger;
        _contestValidator = contestValidator;
        _codeMerger = codeMerger;
        _useIndexRecord = useIndexRecord;
        _indexRecordMerger = indexRecordMerger;
        _votingCardXmlWriter = votingCardXmlWriter;
        _xmlWriterSettings = xmlWriterSettings ?? new XmlWriterSettings
        {
            Encoding = Encoding.UTF8,
            Indent = false,
            Async = true
        };
        _destDir = destDir;
        _stateSupervisor = stateSupervisor;
        _vcpsContext = vcpsContext;
        _dynamicDataMatrixCodeWriter = dynamicDataMatrixCodeWriter;
    }

    /// <summary>
    /// Merges voter data into a voting card layout, writes the voting card to an XML file,
    /// and produces a GenerateVotingCardCommand once all voting cards for a file are completed.
    /// </summary>
    public void Consume(ProducedData inputData, IProducer producer, CancellationToken cancellationToken)
    {
        var voter = (VoterBo)inputData.Data;
        Logger.Info("Merge [VoterIdentification: {0}]", voter.VoterIdentification);
        var votingCardLayout = new VotingCardLayout();
        var dynamicDataMatrixCode = new DynamicDataMatrixCode();

        _votersMerger.MergeVoter(votingCardLayout, voter);

        var municipalities = _vcpsContext.Municipalities;

        if (municipalities == null)
        {
            Logger.Error(Error.TransformDataCommandNullMunicipalities);
            return;
        }

        _municipalityMerger.Merge(municipalities, votingCardLayout, dynamicDataMatrixCode);

        var contest = _vcpsContext.Contest;

        if (contest == null)
        {
            Logger.Error(Error.TransformDataCommandNullContest);
            return;
        }

        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        _contestMerger.Merge(votingCardLayout, contest);

        _imageMerger.Merge(votingCardLayout);

        var votingCardConfig = _vcpsContext.VotingCardConfig;

        if (votingCardConfig == null)
        {
            Logger.Error(Error.TransformDataCommandNullVotingCardConfig);
            return;
        }

        _votingCardConfigMerger.Merge(votingCardLayout, votingCardConfig, contest);

        Logger.Info("ContestValidator [Reference : {0}]", votingCardLayout.VoterIdentification);
        _contestValidator.Valid(votingCardLayout);

        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        var codeIndex = _vcpsContext.CodeIndex;

        if (codeIndex == null)
        {
            Logger.Error(Error.TransformDataCommandNullCodeIndex);
            return;
        }

        _codeMerger.Merge(votingCardLayout, codeIndex);

        var indexRecord = _vcpsContext.IndexRecord;

        if (indexRecord == null)
        {
            Logger.Error(Error.TransformDataCommandNullIndexRecord);
            return;
        }

        if (_useIndexRecord)
        {
            _indexRecordMerger.Merge(votingCardLayout, indexRecord, municipalities);
        }

        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        if (dynamicDataMatrixCode.IsOutGoingMailDynamic || dynamicDataMatrixCode.IsReturnMailDynamic)
        {
            _dynamicDataMatrixCodeWriter.Write(votingCardLayout, dynamicDataMatrixCode);
        }

        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        var lazy = _cards.GetOrAdd(votingCardLayout.EvotingConfigFileName, fileName =>
        {
            return new Lazy<VotingCardWriter>(() => LazyFactory(fileName),
                LazyThreadSafetyMode.ExecutionAndPublication);
        });

        lock (lazy)
        {
            Logger.Info("Write  [VotingCard: {0}]", votingCardLayout.VoterIdentification);

            var votingCardWriter = lazy.Value;

            _votingCardXmlWriter.WriteVotingCard(votingCardWriter.XmlWriter, votingCardLayout);
            votingCardWriter.Count++;

            Logger.Debug("Write  [Count: {0}/{1}]", votingCardWriter.Count, votingCardLayout.NumberOfEnvelope);

            if (votingCardLayout.NumberOfEnvelope != votingCardWriter.Count)
            {
                return;
            }

            _votingCardXmlWriter.End(votingCardWriter.XmlWriter);
            votingCardWriter.XmlWriter.Close();
            votingCardWriter.XmlWriter.Dispose();
            _cards.TryRemove(votingCardLayout.EvotingConfigFileName, out _);

            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }

            string file = votingCardWriter.File;

            _stateSupervisor.Transform(inputData.SourceId, cancellationToken);

            var outputData = new ProducedData(inputData.SourceId, file);
            producer.Produce<GenerateVotingCardCommand>(outputData);
        }
    }

    /// <summary>
    /// Lazily creates a new XML writer and starts writing the voting card XML file.
    /// </summary>
    private VotingCardWriter LazyFactory(string fileName)
    {
        Directory.CreateDirectory(_destDir);
        string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
        string file = Path.Combine(_destDir, fileNameWithoutExtension + ".xml");
        Logger.Debug("LazyFactory [DestDir  : {0}]", _destDir);
        Logger.Debug("LazyFactory [File     : {0}]", file);
        Logger.Debug("LazyFactory [Encoding : {0}]", _xmlWriterSettings.Encoding.ToString());
        Logger.Debug("LazyFactory [Indent   : {0}]", _xmlWriterSettings.Indent);
        Logger.Debug("LazyFactory [Async    : {0}]", _xmlWriterSettings.Async);

        var xmlWriter = XmlWriter.Create(file, _xmlWriterSettings);
        var votingCardWriter = new VotingCardWriter
        {
            File = file,
            XmlWriter = xmlWriter,
            Count = 0
        };
        _votingCardXmlWriter.Begin(votingCardWriter.XmlWriter);
        return votingCardWriter;
    }
}
