// (c) Copyright 2025 Swiss Post Ltd.

using Stateless;

namespace Impression.Business.Supervisor;

public class InputFileState
{
    private readonly bool _signatureEnabled;
    private readonly bool _encryptionPsExecution;
    private readonly bool _encryptionPdfExecution;

    public InputFileState(string identifier)
    {
        Identifier = identifier;
    }

    public InputFileState(string identifier, bool signatureEnabled, bool encryptionPsExecution, bool encryptionPdfExecution)
    {
        Identifier = identifier;
        _signatureEnabled = signatureEnabled;
        _encryptionPsExecution = encryptionPsExecution;
        _encryptionPdfExecution = encryptionPdfExecution;
        ConfigureStateMachine();
    }

    public string Identifier { get; }

    public InputFileIdentifierState InputFileIdentifierState { get; private set; }

    internal StateMachine<InputFileIdentifierState, InputFileIdentifierTrigger> StateMachine { get; private set; }

    private void ConfigureStateMachine()
    {
        //Dans la documentation se trouve un diagramme permettant d'expliquer graphiquement ce code
        StateMachine = new StateMachine<InputFileIdentifierState, InputFileIdentifierTrigger>(
            () => InputFileIdentifierState,
            inputFileIdentifierState => InputFileIdentifierState = inputFileIdentifierState);

        StateMachine.Configure(InputFileIdentifierState.Started)
            .Permit(InputFileIdentifierTrigger.Empty, InputFileIdentifierState.Empty)
            .Permit(InputFileIdentifierTrigger.Read, InputFileIdentifierState.Read)
            .Permit(InputFileIdentifierTrigger.Stop, InputFileIdentifierState.Stopped);

        StateMachine.Configure(InputFileIdentifierState.Empty)
            .Permit(InputFileIdentifierTrigger.Stop, InputFileIdentifierState.Stopped);

        StateMachine.Configure(InputFileIdentifierState.Read)
            .Permit(InputFileIdentifierTrigger.Transform, InputFileIdentifierState.Transformed)
            .Permit(InputFileIdentifierTrigger.Stop, InputFileIdentifierState.Stopped);

        StateMachine.Configure(InputFileIdentifierState.Transformed)
            .Permit(InputFileIdentifierTrigger.Render, InputFileIdentifierState.Rendered)
            .Permit(InputFileIdentifierTrigger.Stop, InputFileIdentifierState.Stopped);

        StateMachine.Configure(InputFileIdentifierState.Rendered)
            .Permit(InputFileIdentifierTrigger.PdfRender, InputFileIdentifierState.PdfRendered)
            .Permit(InputFileIdentifierTrigger.Stop, InputFileIdentifierState.Stopped);

        StateMachine.Configure(InputFileIdentifierState.PdfRendered)
            .PermitIf(InputFileIdentifierTrigger.SignPs, InputFileIdentifierState.PsSigned,
                () => _signatureEnabled,
                "_sign == true")
            .PermitIf(InputFileIdentifierTrigger.ZipPs, InputFileIdentifierState.PsZipped,
                () => !_signatureEnabled,
                "_sign == false")
            .Permit(InputFileIdentifierTrigger.Stop, InputFileIdentifierState.Stopped);

        StateMachine.Configure(InputFileIdentifierState.PsSigned)
            .Permit(InputFileIdentifierTrigger.ZipPs, InputFileIdentifierState.PsZipped)
            .Permit(InputFileIdentifierTrigger.Stop, InputFileIdentifierState.Stopped);

        StateMachine.Configure(InputFileIdentifierState.PsZipped)
            .PermitIf(InputFileIdentifierTrigger.SignPdf, InputFileIdentifierState.PdfSigned,
                () => _signatureEnabled,
                "_sign == true")
            .PermitIf(InputFileIdentifierTrigger.ZipPdf, InputFileIdentifierState.PdfZipped,
                () => !_signatureEnabled,
                "_sign == false")
            .Permit(InputFileIdentifierTrigger.Stop, InputFileIdentifierState.Stopped);

        StateMachine.Configure(InputFileIdentifierState.PdfSigned)
            .Permit(InputFileIdentifierTrigger.ZipPdf, InputFileIdentifierState.PdfZipped)
            .Permit(InputFileIdentifierTrigger.Stop, InputFileIdentifierState.Stopped);

        StateMachine.Configure(InputFileIdentifierState.PdfZipped)
            .PermitIf(InputFileIdentifierTrigger.EncryptPs, InputFileIdentifierState.PsEncrypted,
                () => _encryptionPsExecution,
                "_cryptPs == true")
            .PermitIf(InputFileIdentifierTrigger.EncryptPdf, InputFileIdentifierState.PdfEncrypted,
                () => !_encryptionPsExecution && _encryptionPdfExecution,
                "_cryptPs == false && _cryptPdf == true")
            .PermitIf(InputFileIdentifierTrigger.Finish, InputFileIdentifierState.Finished,
                () => !_encryptionPsExecution && !_encryptionPdfExecution,
                "_cryptPs == false && _cryptPdf == false")
            .Permit(InputFileIdentifierTrigger.Stop, InputFileIdentifierState.Stopped);

        StateMachine.Configure(InputFileIdentifierState.PsEncrypted)
            .PermitIf(InputFileIdentifierTrigger.EncryptPdf, InputFileIdentifierState.PdfEncrypted,
                () => _encryptionPdfExecution,
                "_cryptPdf == true")
            .PermitIf(InputFileIdentifierTrigger.Finish, InputFileIdentifierState.Finished,
                () => !_encryptionPdfExecution,
                "_cryptPdf == false")
            .Permit(InputFileIdentifierTrigger.Stop, InputFileIdentifierState.Stopped);

        StateMachine.Configure(InputFileIdentifierState.PdfEncrypted)
            .Permit(InputFileIdentifierTrigger.Finish, InputFileIdentifierState.Finished)
            .Permit(InputFileIdentifierTrigger.Stop, InputFileIdentifierState.Stopped);

        StateMachine.Configure(InputFileIdentifierState.Finished)
            .Permit(InputFileIdentifierTrigger.Stop, InputFileIdentifierState.Stopped);

        StateMachine.Configure(InputFileIdentifierState.Stopped)
            .Permit(InputFileIdentifierTrigger.Start, InputFileIdentifierState.Started);
    }
}