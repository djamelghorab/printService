// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.Crypto.Encryption;
using Impression.Business.IndexRecord;
using Impression.Business.Municipalities;
using Impression.Business.VotingCard;
using Impression.Configuration.Interfaces;
using Impression.Engine.Commands.Utils;
using Impression.Engine.Data;
using Impression.Generated.IndexRecordXml;
using System.IO;
using System.Threading;

namespace Impression.Engine.Commands;

/// <summary>
/// Command that reads the initial configuration data including 
/// municipalities, index records, and voting card settings.
/// </summary>
public class ReadInputConfigurationCommand : ICommand
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ReadInputConfigurationCommand));

    private readonly MunicipalityFileReader _municipalityFileReader;
    private readonly string _xmlMunicipalitiesResource;
    private readonly VcpsContext _vcpsContext;
    private readonly bool _used;
    private readonly IndexRecordFileReader _indexRecordFileReader;
    private readonly string _indexRecordFilePath;
    private readonly VotingCardConfigReader _votingCardConfigReader;
    private readonly IVotingCardConfig _votingCardConfig;
    private readonly FileEncryptor _fileEncryptor;

    /// <summary>
    /// Initializes a new instance of the ReadInputConfigurationCommand class.
    /// </summary>
    public ReadInputConfigurationCommand(
        MunicipalityFileReader municipalityFileReader,
        string xmlMunicipalitiesResource,
        VcpsContext vcpsContext,
        bool used,
        IndexRecordFileReader indexRecordFileReader,
        string indexRecordFilePath,
        VotingCardConfigReader votingCardConfigReader,
        IVotingCardConfig votingCardConfig,
        FileEncryptor fileEncryptor)
    {
        _municipalityFileReader = municipalityFileReader;
        _xmlMunicipalitiesResource = xmlMunicipalitiesResource;
        _vcpsContext = vcpsContext;
        _used = used;
        _indexRecordFileReader = indexRecordFileReader;
        _indexRecordFilePath = indexRecordFilePath;
        _votingCardConfigReader = votingCardConfigReader;
        _votingCardConfig = votingCardConfig;
        _fileEncryptor = fileEncryptor;
    }

    /// <summary>
    /// Reads the required configuration files and produces a SynchroniseContextCommand.
    /// </summary>
    public void Consume(ProducedData inputData, IProducer producer, CancellationToken cancellationToken)
    {
        ReadMunicipalitiesConfig();

        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        ReadIndexRecordConfig();

        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        ReadVotingCardConfig();
        ValidateEncryptionConfig();

        producer.Produce<SynchroniseContextCommand>(inputData);
    }

    /// <summary>
    /// Reads the municipalities configuration from the embedded XML resource 
    /// and updates the application context.
    /// </summary>
    private void ReadMunicipalitiesConfig()
    {
        Logger.Info("ReadMunicipalitiesConfig [Embedded ressource :{0}]", _xmlMunicipalitiesResource);
        var municipalities = _municipalityFileReader.Read(_xmlMunicipalitiesResource);
        _vcpsContext.Municipalities = municipalities;
    }

    /// <summary>
    /// Reads the index record file if enabled and updates the application context, 
    /// otherwise initializes an empty index record.
    /// </summary>
    private void ReadIndexRecordConfig()
    {
        Logger.Info("Used : {0}", _used);

        if (!_used)
        {
            _vcpsContext.IndexRecord = new IndexRecord();
            return;
        }

        Logger.Info("Read [{0}]", _indexRecordFilePath);

        using var stream = new FileStream(_indexRecordFilePath, FileMode.Open, FileAccess.Read);
        var indexRecord = _indexRecordFileReader.Read(stream);
        _vcpsContext.IndexRecord = indexRecord;
    }

    /// <summary>
    /// Reads the voting card configuration and updates the application context.
    /// </summary>
    private void ReadVotingCardConfig()
    {
        var votingCardConfig = _votingCardConfigReader.Read(_votingCardConfig);
        _vcpsContext.VotingCardConfig = votingCardConfig;
    }

    /// <summary>
    /// Reads the Encryption Config and make sure that the password is strong enough
    /// </summary>
    private void ValidateEncryptionConfig()
    {
        _fileEncryptor.CheckPasswordComplexity();
    }
}
