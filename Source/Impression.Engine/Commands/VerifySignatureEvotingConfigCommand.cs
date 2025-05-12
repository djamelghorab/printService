// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.Crypto.Signature;
using Impression.Business.Supervisor;
using Impression.Business.Utils;
using Impression.Engine.Commands.Utils;
using Impression.Engine.Data;
using Impression.Enums;
using System.Threading;

namespace Impression.Engine.Commands;

/// <summary>
/// Command that verifies the signatures of e-voting configuration files and initiates their processing.
/// </summary>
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

    /// <summary>
    /// Initializes a new instance of the VerifySignatureEvotingConfigCommand class.
    /// </summary>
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

    /// <summary>
    /// Verifies the signatures of e-voting configuration files.
    /// For the first valid file, produces a ReadInputEvotingConfigCommand to read input data.
    /// For each processed file, produces a SynchroniseContextCommand to synchronize the application state.
    /// </summary>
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
                // We send the contest data only once because it is provided in the same way
                // across all configuration files. Only the voters are different between files.
                producer.Produce<ReadInputEvotingConfigCommand>(outputData);
            }

            _vcpsContext.EvotingConfigFilesRead.TryUpdate(file, true, false);

            producer.Produce<SynchroniseContextCommand>(null);
        }
    }

    /// <summary>
    /// Verifies the digital signature of a single e-voting configuration file.
    /// </summary>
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
