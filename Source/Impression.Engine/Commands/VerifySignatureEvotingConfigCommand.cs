// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.Crypto.Signature;
using Impression.Business.EvotingConfig;
using Impression.Business.Supervisor;
using Impression.Business.Utils;
using Impression.Configuration.Interfaces;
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
    private readonly EvotingConfigFileFilter _evotingConfigFileFilter;
    private readonly IStateSupervisor _stateSupervisor;
    private readonly SignatureVerifier _signatureVerifier;
    private readonly ISupervisorConfig _supervisorConfig;
    private readonly string _contestDir;

    private bool _firstContest;

    /// <summary>
    /// Initializes a new instance of the VerifySignatureEvotingConfigCommand class.
    /// </summary>
    public VerifySignatureEvotingConfigCommand(
        VcpsContext vcpsContext,
        DisFileFinder disFileFinder,
        EvotingConfigFileFilter evotingConfigFileFilter,
        IStateSupervisor stateSupervisor,
        SignatureVerifier signatureVerifier,
        ISupervisorConfig supervisorConfig,
        IDirectoryConfig directoryConfig)
    {
        _vcpsContext = vcpsContext;
        _disFileFinder = disFileFinder;
        _evotingConfigFileFilter = evotingConfigFileFilter;
        _stateSupervisor = stateSupervisor;
        _signatureVerifier = signatureVerifier;
        _supervisorConfig = supervisorConfig;
        _contestDir = directoryConfig.ContestDir;

        _firstContest = true;
    }

    /// <summary>
    /// Verifies the signatures of e-voting configuration files.
    /// For the first valid file, produces a ReadInputEvotingConfigCommand to read input data.
    /// For each processed file, produces a SynchroniseContextCommand to synchronize the application state.
    /// </summary>
    public void Consume(ProducedData inputData, IProducer producer, CancellationToken cancellationToken)
    {
        Logger.Info("List [configurationDir: {0}]", _contestDir);
        var files = _disFileFinder.FindEvotingConfig(_contestDir);
        Logger.Info("List [Number of files in configurationDir : {0}]", files.Count);

        files = _evotingConfigFileFilter.Filter(files);

        if (files.Count == 0)
        {
            Logger.Error(
                Error.VerifySignatureEvotingConfigCommand_Consume,
                "No XML e-voting configuration file have been found.");
        }

        if (!_supervisorConfig.SignatureEnabled)
        {
            Logger.Warning(
                Warning.VerifySignatureEvotingConfigCommand_Consume,
                "Signature verification disabled");
        }

        if (!_supervisorConfig.EncryptionPdfExecution)
        {
            Logger.Warning(
                Warning.VerifySignatureEvotingConfigCommand_Consume,
                "PDF encryption disabled");
        }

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
        if (!_supervisorConfig.SignatureEnabled)
        {
            return;
        }

        Logger.Info("VerifySignature [File: {0}]", file);
        bool verified = _signatureVerifier.ValidateConfiguration(file);

        if (!verified)
        {
            Logger.ErrorAndException(
                Error.VerifySignatureVotingConfigCommandConsumeVerifyFailed,
                "File : [{0}]",
                file);
        }
    }
}
