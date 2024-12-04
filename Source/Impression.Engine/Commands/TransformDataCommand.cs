using Impression.Bo.CarteVote;
using Impression.Bo.EvotingConfig.Register;
using Impression.Business.Communes;
using Impression.Business.EvotingConfig.Contest;
using Impression.Business.EvotingConfig.Register;
using Impression.Business.EvotingPrint;
using Impression.Business.Image;
using Impression.Business.IndexRecord;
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

public class TransformDataCommand : ICommand
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(TransformDataCommand));

    private readonly VotersMerger _electeurMerger;
    private readonly ContestMerger _scrutinMerger;
    private readonly CommuneMerger _communesMerger;
    private readonly IImageMerger _imageMerger;
    private readonly CarteVoteConfigMerger _carteVoteConfigMerger;
    private readonly ContestValidator _contestValidator;
    private readonly CodeMerger _codeMerger;
    private readonly bool _useIndexRecord;
    private readonly IndexRecordMerger _indexRecordMerger;
    private readonly ConcurrentDictionary<string, Lazy<CarteWriter>> _cartes = new();
    private readonly XmlWriterSettings _settings;
    private readonly CarteVoteXmlWriter _xmlwriter;
    private readonly string _destdir;
    private readonly ISupervisor _supervisor;
    private readonly ImpressionContext _ctx;

    public TransformDataCommand(
        VotersMerger electeurMerger,
        ContestMerger scrutinMerger,
        CommuneMerger communesMerger,
        IImageMerger imageMerger,
        CarteVoteConfigMerger carteVoteConfigMerger,
        ContestValidator contestValidator,
        CodeMerger codeMerger,
        bool useIndexRecord,
        IndexRecordMerger indexRecordMerger,
        CarteVoteXmlWriter xmlwriter,
        XmlWriterSettings settings,
        string destdir,
        ISupervisor supervisor,
        ImpressionContext ctx)
    {
        _electeurMerger = electeurMerger;
        _scrutinMerger = scrutinMerger;
        _communesMerger = communesMerger;
        _imageMerger = imageMerger;
        _carteVoteConfigMerger = carteVoteConfigMerger;
        _contestValidator = contestValidator;
        _codeMerger = codeMerger;
        _useIndexRecord = useIndexRecord;
        _indexRecordMerger = indexRecordMerger;
        _xmlwriter = xmlwriter;
        _settings = settings ?? new XmlWriterSettings
        {
            Encoding = Encoding.UTF8,
            Indent = false,
            Async = true
        };
        _destdir = destdir;
        _supervisor = supervisor;
        _ctx = ctx;
    }

    public void Consume(ProduceData data, Action<ItemTypeEnum, ProduceData> produce, CancellationToken cancellationToken)
    {
        var electeur = (VoterBo)data.Data;
        Logger.Info("Merge [RefElecteur: {0}]", electeur.RefElecteur);
        var carte = new CarteVote();

        _electeurMerger.Merge(carte, electeur);
        _electeurMerger.Merge(carte, electeur.Metadata);

        Logger.Info("Merge [Reference: {0}]", carte.Reference);

        var scrutin = _ctx.Contest;

        if (scrutin == null)
        {
            Logger.Error(ErrorEnum.TransformDataCommandNullContest);
            return;
        }

        _scrutinMerger.Merge(carte, scrutin);

        var communes = _ctx.Communes;

        if (communes == null)
        {
            Logger.Error(ErrorEnum.TransformDataCommandNullCommunes);
            return;
        }

        _communesMerger.Merge(communes, carte);

        _imageMerger.Merge(carte);

        var carteVoteConfig = _ctx.CarteVoteConfig;

        if (carteVoteConfig == null)
        {
            Logger.Error(ErrorEnum.TransformDataCommandNullCarteVoteConfig);
            return;
        }

        _carteVoteConfigMerger.Merge(carte, carteVoteConfig, scrutin);

        Logger.Info("ScrutinValidator [Reference : {0}]", carte.Reference);
        _contestValidator.Valid(carte);

        var index = _ctx.CodeIndex;

        if (index == null)
        {
            Logger.Error(ErrorEnum.TransformDataCommandNullCodeIndex);
            return;
        }

        _codeMerger.Merge(carte, index);

        var indexRecord = _ctx.IndexRecord;

        if (indexRecord == null)
        {
            Logger.Error(ErrorEnum.TransformDataCommandNullIndexRecord);
            return;
        }

        if (_useIndexRecord)
        {
            _indexRecordMerger.Merge(carte, indexRecord, communes);
        }

        Logger.Info("Write  [CarteVote: {0}]", carte.Reference);
        var cover = carte.Coverpage;

        var lazy = _cartes.GetOrAdd(carte.NomFichier, s =>
        {
            return new Lazy<CarteWriter>(() => LazyFactory(s, cover),
                LazyThreadSafetyMode.ExecutionAndPublication);
        });

        lock (lazy)
        {
            var carteWriter = lazy.Value;
            _xmlwriter.Carte(carteWriter.XmlWriter, carte);
            carteWriter.Count++;

            Logger.Debug("Write  [Count: {0}/{1}]", carteWriter.Count, carte.NombreEnveloppe);

            if (carte.NombreEnveloppe != carteWriter.Count)
            {
                return;
            }

            _xmlwriter.End(carteWriter.XmlWriter);
            carteWriter.XmlWriter.Close();
            carteWriter.XmlWriter.Dispose();
            _cartes.TryRemove(carte.NomFichier, out _);

            string file = carteWriter.File;

            _supervisor.Transform(data.SourceId, cancellationToken);

            var producedata = new ProduceData(data.SourceId, file);
            produce(ItemTypeEnum.DataTransformed, producedata);
        }
    }

    private CarteWriter LazyFactory(string filename, CoverPage cover)
    {
        Directory.CreateDirectory(_destdir);
        string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filename);
        string file = Path.Combine(_destdir, fileNameWithoutExtension + ".xml");
        Logger.Debug("LazyFactory [DestDir  : {0}]", _destdir);
        Logger.Debug("LazyFactory [File     : {0}]", file);
        Logger.Debug("LazyFactory [Encoding : {0}]", _settings.Encoding.ToString());
        Logger.Debug("LazyFactory [Indent   : {0}]", _settings.Indent);
        Logger.Debug("LazyFactory [Async    : {0}]", _settings.Async);

        var w = XmlWriter.Create(file, _settings);
        var cartewriter = new CarteWriter
        {
            File = file,
            XmlWriter = w,
            Count = 0
        };
        _xmlwriter.Begin(cartewriter.XmlWriter);
        _xmlwriter.CoverPage(cartewriter.XmlWriter, cover);
        return cartewriter;
    }

    public void Dispose()
    {
        foreach (var lazy in _cartes.Values)
        {
            try
            {
                lazy.Value.XmlWriter.Close();
                lazy.Value.XmlWriter.Dispose();
            }
            catch (Exception)
            {
                // nothing
            }
        }
    }
}
