using Impression.Business.Crypto.Signature;
using Impression.Business.Supervisor;
using Impression.Business.Utils;
using Impression.Engine.Data;
using Impression.Enums;
using System;
using System.Threading;

namespace Impression.Engine.Commands;

public class VerifySignatureEvotingConfigCommand<T> : ICommand
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(VerifySignatureEvotingConfigCommand<T>));

    private readonly ImpressionContext _context;
    private readonly DisFileFinder _fileFinder;
    private readonly ISupervisor _supervisor;
    private readonly bool _verificationEnabled;
    private readonly SignatureVerifier _signatureVerifier;
    private readonly string _evotingFilesDirectory;

    private bool _firstScrutin;

    public VerifySignatureEvotingConfigCommand(
        ImpressionContext context,
        DisFileFinder fileFinder,
        ISupervisor supervisor,
        bool verificationEnabled,
        SignatureVerifier signatureVerifier,
        string evotingFilesDirectory)
    {
        _context = context;
        _fileFinder = fileFinder;
        _supervisor = supervisor;
        _verificationEnabled = verificationEnabled;
        _signatureVerifier = signatureVerifier;
        _evotingFilesDirectory = evotingFilesDirectory;
        _firstScrutin = true;
    }

    public void Consume(ProduceData data, Action<ItemTypeEnum, ProduceData> produce, CancellationToken cancellationToken)
    {
        Logger.Info("List [configurationDir: {0}]", _evotingFilesDirectory);
        var files = _fileFinder.ListConfiguration(_evotingFilesDirectory);
        Logger.Info("List [Number of files in configurationDir : {0}]", files.Count);

        foreach (string file in files)
        {
            _context.EvotingConfigFilesRead.TryAdd(file, false);
            _context.EvotingConfigFilesReadyToProcess.TryAdd(file, false);
        }

        foreach (string file in files)
        {
            Logger.Info("Supervisor [Start : {0}]", file);
            _supervisor.Start(file);

            VerifySignature(file);

            var producedata = new ProduceData(file, null);

            if (_firstScrutin)
            {
                _firstScrutin = false;
                //20171010
                //On envoi une seule fois le scrutin car il est renseigné de manière
                //identique sur tous les fichiers de configuration
                produce(ItemTypeEnum.EvotingContestVerified, producedata);
            }

            _context.EvotingConfigFilesRead.TryUpdate(file, true, false);

            produce(ItemTypeEnum.EvotingConfigVerified, null);
        }
    }

    private void VerifySignature(string file)
    {
        if (!_verificationEnabled)
        {
            return;
        }

        Logger.Info("VerifySignature [File: {0}]", file);
        bool verified = _signatureVerifier.ValidateConfiguration(file);

        if (!verified)
        {
            Logger.ErrorAndException(ErrorEnum.VerifySignatureVotingConfigCommandConsumeVerifyFailed,
                "File : [{0}]", file);
        }
    }
}
