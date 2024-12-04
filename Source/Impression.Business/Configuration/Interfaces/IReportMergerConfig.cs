namespace Impression.Business.Configuration.Interfaces;

public interface IReportMergerConfig
{
    string ReportLogo { get; }
    string ReportEntete { get; }
    string ReportTitre { get; }
    string ReportSousTitre { get; }
    string ReportBulletinVoteDu { get; }
    string ReportDescription { get; }
    string ReportComplement { get; }
    string ReportTotalTestElectors { get; }
    string ReportTotalProductionElectors { get; }
    string ReportTotalElectors { get; }
    string ReportLivraison { get; }
    string ReportSignature { get; }
    string ReportProcessus { get; }
    string ReportNom { get; }
    string ReportDateSignature { get; }
    string ReportCentreDImpression { get; }
    string ReportEnteteListe { get; }
    string ReportSuisseDeLEtranger { get; }
    string ReportPage { get; }
    string ReportPageSur { get; }
    string ReportColonneRefElecteur { get; }
    string ReportColonneElecteur { get; }
}
