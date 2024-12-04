using Stateless;

namespace Impression.Business.Supervisor;

public class FileElecteurDat
{
    private readonly bool _sign;
    private readonly bool _cryptPs;
    private readonly bool _cryptPdf;

    public FileElecteurDat(string identifier)
    {
        Identifier = identifier;
    }

    public FileElecteurDat(string identifier, bool sign, bool cryptPs, bool cryptPdf)
    {
        Identifier = identifier;
        _sign = sign;
        _cryptPs = cryptPs;
        _cryptPdf = cryptPdf;
        ConfigureStateMachine();
    }

    public string Identifier { get; }

    public ElecteurDatIdentifierStateEnum ElecteurDatIdentifierStateEnum { get; private set; }

    internal StateMachine<ElecteurDatIdentifierStateEnum, ElecteurDatIdentifierTriggerEnum> StateMachine { get; private set; }

    private void ConfigureStateMachine()
    {
        //Dans la documentation se trouve un diagramme permettant d'expliquer graphiquement ce code
        StateMachine = new StateMachine<ElecteurDatIdentifierStateEnum, ElecteurDatIdentifierTriggerEnum>(
            () => ElecteurDatIdentifierStateEnum,
            s => ElecteurDatIdentifierStateEnum = s);

        StateMachine.Configure(ElecteurDatIdentifierStateEnum.Started)
            .Permit(ElecteurDatIdentifierTriggerEnum.Empty, ElecteurDatIdentifierStateEnum.Empty)
            .Permit(ElecteurDatIdentifierTriggerEnum.Read, ElecteurDatIdentifierStateEnum.Read)
            .Permit(ElecteurDatIdentifierTriggerEnum.Stop, ElecteurDatIdentifierStateEnum.Stopped);

        StateMachine.Configure(ElecteurDatIdentifierStateEnum.Empty)
            .Permit(ElecteurDatIdentifierTriggerEnum.Stop, ElecteurDatIdentifierStateEnum.Stopped);

        StateMachine.Configure(ElecteurDatIdentifierStateEnum.Read)
            .Permit(ElecteurDatIdentifierTriggerEnum.Transform, ElecteurDatIdentifierStateEnum.Transformed)
            .Permit(ElecteurDatIdentifierTriggerEnum.Stop, ElecteurDatIdentifierStateEnum.Stopped);

        StateMachine.Configure(ElecteurDatIdentifierStateEnum.Transformed)
            .Permit(ElecteurDatIdentifierTriggerEnum.Render, ElecteurDatIdentifierStateEnum.Rendered)
            .Permit(ElecteurDatIdentifierTriggerEnum.Stop, ElecteurDatIdentifierStateEnum.Stopped);

        StateMachine.Configure(ElecteurDatIdentifierStateEnum.Rendered)
            .Permit(ElecteurDatIdentifierTriggerEnum.PdfRender, ElecteurDatIdentifierStateEnum.PdfRendered)
            .Permit(ElecteurDatIdentifierTriggerEnum.Stop, ElecteurDatIdentifierStateEnum.Stopped);

        StateMachine.Configure(ElecteurDatIdentifierStateEnum.PdfRendered)
            .PermitIf(ElecteurDatIdentifierTriggerEnum.SignPs, ElecteurDatIdentifierStateEnum.PsSigned,
                () => _sign,
                "_sign == true")
            .PermitIf(ElecteurDatIdentifierTriggerEnum.ZipPs, ElecteurDatIdentifierStateEnum.PsZipped,
                () => !_sign,
                "_sign == false")
            .Permit(ElecteurDatIdentifierTriggerEnum.Stop, ElecteurDatIdentifierStateEnum.Stopped);

        StateMachine.Configure(ElecteurDatIdentifierStateEnum.PsSigned)
            .Permit(ElecteurDatIdentifierTriggerEnum.ZipPs, ElecteurDatIdentifierStateEnum.PsZipped)
            .Permit(ElecteurDatIdentifierTriggerEnum.Stop, ElecteurDatIdentifierStateEnum.Stopped);

        StateMachine.Configure(ElecteurDatIdentifierStateEnum.PsZipped)
            .PermitIf(ElecteurDatIdentifierTriggerEnum.SignPdf, ElecteurDatIdentifierStateEnum.PdfSigned,
                () => _sign,
                "_sign == true")
            .PermitIf(ElecteurDatIdentifierTriggerEnum.ZipPdf, ElecteurDatIdentifierStateEnum.PdfZipped,
                () => !_sign,
                "_sign == false")
            .Permit(ElecteurDatIdentifierTriggerEnum.Stop, ElecteurDatIdentifierStateEnum.Stopped);

        StateMachine.Configure(ElecteurDatIdentifierStateEnum.PdfSigned)
            .Permit(ElecteurDatIdentifierTriggerEnum.ZipPdf, ElecteurDatIdentifierStateEnum.PdfZipped)
            .Permit(ElecteurDatIdentifierTriggerEnum.Stop, ElecteurDatIdentifierStateEnum.Stopped);

        StateMachine.Configure(ElecteurDatIdentifierStateEnum.PdfZipped)
            .PermitIf(ElecteurDatIdentifierTriggerEnum.CryptPs, ElecteurDatIdentifierStateEnum.PsCrypted,
                () => _cryptPs,
                "_cryptPs == true")
            .PermitIf(ElecteurDatIdentifierTriggerEnum.CryptPdf, ElecteurDatIdentifierStateEnum.PdfCrypted,
                () => !_cryptPs && _cryptPdf,
                "_cryptPs == false && _cryptPdf == true")
            .PermitIf(ElecteurDatIdentifierTriggerEnum.Finish, ElecteurDatIdentifierStateEnum.Finished,
                () => !_cryptPs && !_cryptPdf,
                "_cryptPs == false && _cryptPdf == false")
            .Permit(ElecteurDatIdentifierTriggerEnum.Stop, ElecteurDatIdentifierStateEnum.Stopped);

        StateMachine.Configure(ElecteurDatIdentifierStateEnum.PsCrypted)
            .PermitIf(ElecteurDatIdentifierTriggerEnum.CryptPdf, ElecteurDatIdentifierStateEnum.PdfCrypted,
                () => _cryptPdf,
                "_cryptPdf == true")
            .PermitIf(ElecteurDatIdentifierTriggerEnum.Finish, ElecteurDatIdentifierStateEnum.Finished,
                () => !_cryptPdf,
                "_cryptPdf == false")
            .Permit(ElecteurDatIdentifierTriggerEnum.Stop, ElecteurDatIdentifierStateEnum.Stopped);

        StateMachine.Configure(ElecteurDatIdentifierStateEnum.PdfCrypted)
            .Permit(ElecteurDatIdentifierTriggerEnum.Finish, ElecteurDatIdentifierStateEnum.Finished)
            .Permit(ElecteurDatIdentifierTriggerEnum.Stop, ElecteurDatIdentifierStateEnum.Stopped);

        StateMachine.Configure(ElecteurDatIdentifierStateEnum.Finished)
            .Permit(ElecteurDatIdentifierTriggerEnum.Stop, ElecteurDatIdentifierStateEnum.Stopped);

        StateMachine.Configure(ElecteurDatIdentifierStateEnum.Stopped)
            .Permit(ElecteurDatIdentifierTriggerEnum.Start, ElecteurDatIdentifierStateEnum.Started);
    }
}