using Impression.Bo.EvotingConfig.Contest;
using Impression.Bo.EvotingConfig.Register;
using Impression.Bo.Report;
using Impression.Business.Configuration.Interfaces;
using Impression.Business.Utils.Ext;
using System.Collections.Generic;
using System.Linq;

namespace Impression.Business.Report;

public class ReportMerger
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ReportMerger));

    private const string TestFileNamingConvention = "test_control";
    private readonly IReportMergerConfig _config;
    private readonly bool _isDebug;

    public ReportMerger(IReportMergerConfig config, bool isDebug)
    {
        _config = config;
        _isDebug = isDebug;
    }

    public void Merge(Bo.Report.Report report)
    {
        Logger.Debug("Merge [Report with config : {0}]", _config.ReportTitre);

        report.DeliveryNote.Debug = _isDebug;
        report.PrintedCardList.Debug = _isDebug;

        report.DeliveryNote.LogoPath = _config.ReportLogo.FopPath();
        report.DeliveryNote.Entete = _config.ReportEntete;
        report.DeliveryNote.Titre = _config.ReportTitre;
        report.DeliveryNote.SousTitre = _config.ReportSousTitre;
        report.DeliveryNote.BulletinVoteDu = _config.ReportBulletinVoteDu;
        report.DeliveryNote.Description = _config.ReportDescription;
        report.DeliveryNote.Complement = _config.ReportComplement;
        report.DeliveryNote.TotalTestElectorsLabel = _config.ReportTotalTestElectors;
        report.DeliveryNote.TotalProductionElectorsLabel = _config.ReportTotalProductionElectors;
        report.DeliveryNote.TotalElectorsLabel = _config.ReportTotalElectors;
        report.DeliveryNote.Livraison = _config.ReportLivraison;
        report.DeliveryNote.Signature = _config.ReportSignature;
        report.DeliveryNote.Processus = _config.ReportProcessus;
        report.DeliveryNote.Nom = _config.ReportNom;
        report.DeliveryNote.DateSignature = _config.ReportDateSignature;
        report.DeliveryNote.CentreDImpression = _config.ReportCentreDImpression;
        report.PrintedCardList.EnteteListe = _config.ReportEnteteListe;
        report.PrintedCardList.SuisseDeLEtranger = _config.ReportSuisseDeLEtranger;
        report.PrintedCardList.Page = _config.ReportPage;
        report.PrintedCardList.PageSur = _config.ReportPageSur;
        report.PrintedCardList.ColonneRefElecteur = _config.ReportColonneRefElecteur;
        report.PrintedCardList.ColonneElecteur = _config.ReportColonneElecteur;
    }

    public void Merge(Bo.Report.Report report, ContestBo scrutin)
    {
        Logger.Debug("Merge [Report with ballot : {0}]", _config.ReportTitre);

        report.DeliveryNote.DateBulletinVote = scrutin.Date;
        report.DeliveryNote.BulletinVoteDu = string.Format(report.DeliveryNote.BulletinVoteDu, report.DeliveryNote.DateBulletinVote);
    }

    public void Merge(Bo.Report.Report report, IEnumerable<VoterBo> electeurs)
    {
        Logger.Debug("Merge [Report with voters : {0}]", _config.ReportTitre);

        UpdateDateListeElectorale(report, electeurs);
        UpdateComplement(report);

        foreach (var electeur in electeurs)
        {
            AddElecteur(report, electeur);

            UpdateGroupe(report, electeur);
        }

        UpdateDescription(report);
    }

    private void UpdateDateListeElectorale(Bo.Report.Report report, IEnumerable<VoterBo> electeurs)
    {
        if (report.DeliveryNote.DateListeElectorale != "")
        {
            return;
        }

        if (!electeurs.Any())
        {
            return;
        }

        report.DeliveryNote.DateListeElectorale = electeurs.First().Metadata.VO11DateScrutin;
    }

    private void UpdateComplement(Bo.Report.Report report)
    {
        report.DeliveryNote.Complement = string.Format(report.DeliveryNote.Complement, report.DeliveryNote.DateListeElectorale);
    }

    private void UpdateDescription(Bo.Report.Report report)
    {
        report.DeliveryNote.Description = string.Format(report.DeliveryNote.Description, report.DeliveryNote.TotalElectors);
    }

    private void AddElecteur(Bo.Report.Report report, VoterBo electeur)
    {
        var electorReport = CreateElecteur(electeur);
        report.PrintedCardList.Electeurs.Add(electorReport);
        IncrementCounters(report, electeur);
    }

    private void IncrementCounters(Bo.Report.Report report, VoterBo electeur)
    {
        var inputFileName = electeur?.Metadata?.FI10NomFichier;

        // DIS files containing test_control are test files
        if (inputFileName.ToLowerInvariant().Contains(TestFileNamingConvention))
        {
            report.DeliveryNote.TotalTestElectors += 1;
        }
        else
        {
            report.DeliveryNote.TotalProductionElectors += 1;
        }

        report.DeliveryNote.TotalElectors += 1;
    }

    private void UpdateGroupe(Bo.Report.Report report, VoterBo electeur)
    {
        var meta = electeur.Metadata;

        string nomFichier = meta.FI10NomFichier;

        if (!UpdateIfGroupeExists(report, nomFichier))
        {
            AddGroupe(report, nomFichier);
        }
    }

    private void AddGroupe(Bo.Report.Report report, string nomFichier)
    {
        var groupe = CreateGroupe(nomFichier);

        if (report.DeliveryNote.Groupes == null)
        {
            report.DeliveryNote.Groupes = new List<Groupe>();
        }

        report.DeliveryNote.Groupes.Add(groupe);
    }

    private Electeur CreateElecteur(VoterBo electeur)
    {
        var electorReport = new Electeur
        {
            Reference = electeur.RefElecteur,
            NomPrenom = electeur.ReportNomPrenom,
            Adresse2 = electeur.Adresse2,
            Adresse3 = electeur.Adresse3,
            Adresse4 = electeur.Adresse4,
            Adresse5 = electeur.Adresse5,
            Adresse6 = electeur.Adresse6,
            Adresse7 = electeur.Adresse7
        };

        return electorReport;
    }

    private Groupe CreateGroupe(string nomFichier)
    {
        var groupe = new Groupe
        {
            NomFichier = nomFichier,
            NbElecteurs = 1,
        };

        return groupe;
    }

    private bool UpdateIfGroupeExists(Bo.Report.Report report, string nomFichier)
    {
        foreach (var groupe in report.DeliveryNote.Groupes)
        {
            if (nomFichier == groupe.NomFichier)
            {
                groupe.NbElecteurs += 1;
                return true;
            }
        }

        return false;
    }
}
