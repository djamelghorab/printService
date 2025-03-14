// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.Crypto.Signature;
using Impression.Business.Supervisor;
using Impression.Business.Utils;
using Impression.Engine.Commands.Utils;
using Impression.Engine.Data;
using Impression.Enums;
using System.Threading;

namespace Impression.Engine.Commands;

public class VerifySignatureEvotingConfigCommand : ICommand
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(VerifySignatureEvotingConfigCommand));

    private readonly VcpsContext _vcpsContext;
    private readonly DisFileFinder _disFileFinder;
    private readonly IStateSupervisor _stateSupervisor;
    private readonly bool _verificationEnabled;
    private readonly SignatureVerifier _signatureVerifier;
    private readonly string _evotingFilesDirectory;

    private bool _firstContest;

    public VerifySignatureEvotingConfigCommand(
        VcpsContext vcpsContext,
        DisFileFinder disFileFinder,
        IStateSupervisor stateSupervisor,
        bool verificationEnabled,
        SignatureVerifier signatureVerifier,
        string evotingFilesDirectory)
    {
        _vcpsContext = vcpsContext;
        _disFileFinder = disFileFinder;
        _stateSupervisor = stateSupervisor;
        _verificationEnabled = verificationEnabled;
        _signatureVerifier = signatureVerifier;
        _evotingFilesDirectory = evotingFilesDirectory;
        _firstContest = true;
    }

    public void Consume(ProducedData inputData, IProducer producer, CancellationToken cancellationToken)
    {
        Logger.Info("List [configurationDir: {0}]", _evotingFilesDirectory);
        var files = _disFileFinder.FindEvotingConfig(_evotingFilesDirectory);
        Logger.Info("List [Number of files in configurationDir : {0}]", files.Count);

        foreach (string file in files)
        {
            _vcpsContext.EvotingConfigFilesRead.TryAdd(file, false);
            _vcpsContext.EvotingConfigFilesReadyToProcess.TryAdd(file, false);
        }

        foreach (string file in files)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }

            Logger.Info("Supervisor [Start : {0}]", file);
            _stateSupervisor.Start(file);

            VerifySignature(file);

            var outputData = new ProducedData(file, null);

            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }

            if (_firstContest)
            {
                _firstContest = false;
                //20171010
                //On envoi une seule fois le scrutin car il est renseigné de manière
                //identique sur tous les fichiers de configuration
                producer.Produce<ReadInputEvotingConfigCommand>(outputData);
            }

            _vcpsContext.EvotingConfigFilesRead.TryUpdate(file, true, false);

            producer.Produce<SynchroniseContextCommand>(null);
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
            Logger.ErrorAndException(Error.VerifySignatureVotingConfigCommandConsumeVerifyFailed,
                "File : [{0}]", file);
        }
    }
}
