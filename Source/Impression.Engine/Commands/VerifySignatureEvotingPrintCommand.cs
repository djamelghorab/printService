// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.Crypto.Signature;
using Impression.Business.Utils;
using Impression.Engine.Data;
using Impression.Enums;
using System.Threading;

namespace Impression.Engine.Commands;

/// <summary>
/// Command that verifies (if enabled) the signature of the e-voting print file and produces the command to read its content.
/// </summary>
public class VerifySignatureEvotingPrintCommand : ICommand
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(VerifySignatureEvotingPrintCommand));

    private readonly bool _verificationEnabled;
    private readonly SignatureVerifier _signatureVerifier;
    private readonly DisFileFinder _disFileFinder;
    private readonly string _evotingFilesDirectory;

    /// <summary>
    /// Initializes a new instance of the VerifySignatureEvotingPrintCommand class.
    /// </summary>
    public VerifySignatureEvotingPrintCommand(
        bool verificationEnabled,
        SignatureVerifier signatureVerifier,
        DisFileFinder disFileFinder,
        string evotingFilesDirectory)
    {
        _verificationEnabled = verificationEnabled;
        _signatureVerifier = signatureVerifier;
        _disFileFinder = disFileFinder;
        _evotingFilesDirectory = evotingFilesDirectory;
    }

    /// <summary>
    /// Verifies the signature of the e-voting print file if enabled, and produces a ReadInputEvotingPrintCommand.
    /// </summary>
    public void Consume(ProducedData inputData, IProducer producer, CancellationToken cancellationToken)
    {
        string evotingPrintFile = _disFileFinder.FindEvotingPrint(_evotingFilesDirectory);
        var outputData = new ProducedData(evotingPrintFile, evotingPrintFile);
        Logger.Debug("EvotingPrint [file: {0}]", evotingPrintFile);
        Logger.Info("VerifySignature Verification enabled : [{0}]", _verificationEnabled);

        if (!_verificationEnabled)
        {
            producer.Produce<ReadInputEvotingPrintCommand>(outputData);
            return;
        }

        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        Logger.Info("VerifySignature [File: {0}]", evotingPrintFile);

        bool verified = _signatureVerifier.ValidateEvotingPrint(evotingPrintFile);

        if (!verified)
        {
            Logger.ErrorAndException(Error.VerifySignatureEvotingPrintCommandConsumeVerifyFailed,
                "File : [{0}]", evotingPrintFile);
        }

        producer.Produce<ReadInputEvotingPrintCommand>(outputData);
    }
}
