using Impression.Business.Crypto.Signature;
using Impression.Business.Utils;
using Impression.Engine.Data;
using Impression.Enums;
using System;
using System.Threading;

namespace Impression.Engine.Commands;

public class VerifySignatureEvotingPrintCommand : ICommand
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(VerifySignatureEvotingPrintCommand));

    private readonly bool _verificationEnabled;
    private readonly SignatureVerifier _signatureVerifier;
    private readonly DisFileFinder _disFileFinder;
    private readonly string _evotingFilesDirectory;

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

    public void Consume(ProduceData data, Action<ItemTypeEnum, ProduceData> produce, CancellationToken cancellationToken)
    {
        string evotingPrintFile = _disFileFinder.FindEvotingPrint(_evotingFilesDirectory);
        var produceData = new ProduceData(evotingPrintFile, evotingPrintFile);
        Logger.Debug("EvotinPrint [file: {0}]", evotingPrintFile);
        Logger.Info("VerifySignature Verification enabled : [{0}]", _verificationEnabled);

        if (!_verificationEnabled)
        {
            produce(ItemTypeEnum.EvotingPrintVerified, produceData);
            return;
        }

        Logger.Info("VerifySignature [File: {0}]", evotingPrintFile);

        bool verified = _signatureVerifier.ValidateEvotingPrint(evotingPrintFile);

        if (!verified)
        {
            Logger.ErrorAndException(ErrorEnum.VerifySignatureEvotingPrintCommandConsumeVerifyFailed,
                "File : [{0}]", evotingPrintFile);
        }

        produce(ItemTypeEnum.EvotingPrintVerified, produceData);
    }
}
