using Impression.Business.Communes;
using Impression.Business.Configuration.Interfaces;
using Impression.Business.IndexRecord;
using Impression.Business.VotingCard;
using Impression.Engine.Data;
using Impression.Generated.IndexRecordXml;
using System;
using System.IO;
using System.Threading;

namespace Impression.Engine.Commands;

public class ProcessInputConfigurationCommand : ICommand
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ProcessInputConfigurationCommand));

    private readonly CommunesFileReader _communesFileReader;
    private readonly string _xmlResourceCommunes;
    private readonly ImpressionContext _impressionContext;
    private readonly bool _used;
    private readonly IndexRecordFileReader _indexRecordFileReader;
    private readonly string _indexRecordFilePath;
    private readonly CarteVoteConfigReader _carteVoteConfigReader;
    private readonly ICarteVoteConfig _config;

    public ProcessInputConfigurationCommand(
        CommunesFileReader communesFileReader,
        string xmlResourceCommunes,
        ImpressionContext impressionContext,
        bool used,
        IndexRecordFileReader indexRecordFileReader,
        string indexRecordFilePath,
        CarteVoteConfigReader carteVoteConfigReader,
        ICarteVoteConfig config)
    {
        _communesFileReader = communesFileReader;
        _xmlResourceCommunes = xmlResourceCommunes;
        _impressionContext = impressionContext;
        _used = used;
        _indexRecordFileReader = indexRecordFileReader;
        _indexRecordFilePath = indexRecordFilePath;
        _carteVoteConfigReader = carteVoteConfigReader;
        _config = config;
    }

    public void Consume(ProduceData data, Action<ItemTypeEnum, ProduceData> produce, CancellationToken cancellationToken)
    {
        ReadMunicipalitiesConfig();

        ReadIndexRecordConfig();

        ReadCarteVoteConfig();

        produce(ItemTypeEnum.InputConfigurationProcessed, data);
    }

    private void ReadMunicipalitiesConfig()
    {
        Logger.Info("ReadMunicipalitiesConfig [{0}]", _xmlResourceCommunes);
        var dico = _communesFileReader.Read(_xmlResourceCommunes);
        _impressionContext.Communes = dico;
    }

    private void ReadIndexRecordConfig()
    {
        Logger.Info("Used : {0}", _used);

        if (!_used)
        {
            _impressionContext.IndexRecord = new IndexRecord();
            return;
        }

        Logger.Info("Read [{0}]", _indexRecordFilePath);

        using var stream = new FileStream(_indexRecordFilePath, FileMode.Open, FileAccess.Read);
        var indexRecord = _indexRecordFileReader.Read(stream);
        _impressionContext.IndexRecord = indexRecord;
    }

    private void ReadCarteVoteConfig()
    {
        var carteVoteConfig = _carteVoteConfigReader.Read(_config);
        _impressionContext.CarteVoteConfig = carteVoteConfig;
    }
}
