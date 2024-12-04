using Impression.Bo.CarteVote;
using Impression.Bo.EvotingConfig.Register;
using Impression.Business.Configuration.Interfaces;
using Impression.Business.Utils.Ext;
using System;

namespace Impression.Business.EvotingConfig.Register;

public class VotersMerger
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(VotersMerger));

    private readonly IElecteurMergerConfig _config;
    private readonly ICoverPageConfig _coverpageconfig;

    public VotersMerger(IElecteurMergerConfig config,
        ICoverPageConfig coverpageconfig)
    {
        _config = config;
        _coverpageconfig = coverpageconfig;
    }

    public bool Merge(CarteVote c, VoterBo e)
    {
        Logger.Debug("Merge [Electeur : {0}]", e.RefElecteur);

        c.Position = e.Position;

        c.FirstName = string.IsNullOrEmpty(e.FirstName) ? string.Empty : e.FirstName;
        c.LastName = string.IsNullOrEmpty(e.LastName) ? string.Empty : e.LastName;
        c.StreetHouseNumberDwellingNumber = string.IsNullOrEmpty(e.StreetHouseNumberDwellingNumber) ? string.Empty : e.StreetHouseNumberDwellingNumber;
        c.PostOfficeBox = string.IsNullOrEmpty(e.PostOfficeBox) ? string.Empty : e.PostOfficeBox;
        c.ZipCode = string.IsNullOrEmpty(e.ZipCode) ? string.Empty : e.ZipCode;
        c.Town = string.IsNullOrEmpty(e.Town) ? string.Empty : e.Town;
        c.Country = string.IsNullOrEmpty(e.Country) ? string.Empty : e.Country;

        c.Genre = e.Exp1Civilite;
        c.TypeElecteur = e.TypeElecteur;
        c.NoOfsCommune = e.NoOfsCommune ?? string.Empty;
        c.NomPrenom = e.NomPrenom;
        c.Adresse1 = e.Adresse1;
        c.Adresse2 = e.Adresse2;
        c.Adresse3 = e.Adresse3;
        c.Adresse4 = e.Adresse4;
        c.Adresse5 = e.Adresse5;
        c.Adresse6 = e.Adresse6;
        c.Adresse7 = e.Adresse7;
        c.FrankingArea = e.FrankingArea;
        c.CommuneDe = e.Ville2;
        c.Reference = e.RefElecteur;
        c.RefElecteurFribourg = e.RefElecteurFribourg;
        c.VoterIdentification = e.VoterIdentification;
        c.Droits = e.Droit;
        c.ScrutinDu = e.ScrutinDu;

        c.FingerPrint = FingerPrint("" + e.Finger);
        c.PapierCarteColor = _config.XslFoPapierCarteColor;
        c.Guichet = e.Vote;

        c.DomaineDInfluence = e.DomaineDInfluence;

        c.Coverpage = CoverPage(e);

        if (e.Metadata != null)
        {
            if (e.Metadata.FI10NomFichier != null)
            {
                c.NomFichier = e.Metadata.FI10NomFichier;
            }
            if (e.Metadata.NoCommune != null)
            {
                c.NoCommune = int.Parse(e.Metadata.NoCommune);
            }

            c.NombreEnveloppe = e.Metadata.NombreEnveloppe;
        }

        c.AdresseDeRetour = _config.TextAdresseDeRetour;
        c.Watermark = _config.TextWatermark;

        c.InformationsLegalesDE = _config.TextInformationsLegalesDE;
        c.InformationsLegalesFR = _config.TextInformationsLegalesFR;
        c.InformationsLegalesIT = _config.TextInformationsLegalesIT;
        c.InformationsLegalesRM = _config.TextInformationsLegalesRM;

        c.TextVerificationCodesDE = _config.TextVerificationCodesDE;
        c.TextVerificationCodesFR = _config.TextVerificationCodesFR;
        c.TextVerificationCodesIT = _config.TextVerificationCodesIT;
        c.TextVerificationCodesRM = _config.TextVerificationCodesRM;

        c.FileImageDir = string.Format("{0}/", _config.ImageDir.FopFilePath());

        c.ImageCodeDInitialisation = _config.ImageCodeDInitialisation.FopPath();
        c.ImageCodeDeConfirmation = _config.ImageCodeDeConfirmation.FopPath();
        c.ImageCodeDeFinalisation = _config.ImageCodeDeFinalisation.FopPath();
        c.ImageCodeDeVerification = _config.ImageCodeDeVerification.FopPath();

        c.ImageDatamatrixRetour = _config.ImageDatamatrixRetour.FopPath();

        string dateScrutin = "" + e.ScrutinDu;
        dateScrutin = dateScrutin.Replace("Scrutin du ", "");
        c.DateScrutin = dateScrutin;

        c.AnneeDeNaissance = "" + e.AnneeDeNaissance;

        c.ElecteurAuthorization = e.AuthorizationIdentification;

        return true;
    }

    private string FingerPrint(string p)
    {
        return p.Replace(" ", "  ");
    }

    private CoverPage CoverPage(VoterBo e)
    {
        string nomFichier = e.Metadata.FI10NomFichier.Replace(".xml", "");
        string date = string.Format("{0:dd.MM.yyyy}", DateTime.Now);
        string heure = string.Format("{0:HH:mm}", DateTime.Now);

        // 15012015
        // On veut le nombre total de pages par électeur
        // Le code qui suit est temporaire et doit être remplacé par une version 
        // capable de compter le nombre de page dans le fichier ps/pdf généré
        string nombreDePages = e.Metadata.NombreEnveloppe.ToString();
        string nombreDEnveloppe = e.Metadata.NombreEnveloppe.ToString();

        var cover = new CoverPage
        {
            // 15012015
            // Affranchissement A ou B selon le premier électeur,
            // tous les électeurs dans un même fichier possédant le même.
            Affranchissement = "A",
            Application = _coverpageconfig.CoverApplication,
            ApplicationKern = _coverpageconfig.CoverApplicationKern,
            BannerDebut1 = _coverpageconfig.CoverBannerDebut1,
            BannerDebut2 = _coverpageconfig.CoverBannerDebut2,
            BannerFin = _coverpageconfig.CoverBannerFin,
            Commentaire = _coverpageconfig.CoverCommentaire,
            DateDeProduction = date,
            HeureDeProduction = heure,
            JourDeLivraison = _coverpageconfig.CoverJourDeLivraison,
            Media = _coverpageconfig.CoverMedia,
            MiseSousPli = _coverpageconfig.CoverMiseSousPli,
            NombreDeCopie = _coverpageconfig.CoverNombreDeCopie,
            NombreDeCoteParPage = nombreDePages,
            NomDuFichier = nomFichier,
            NombreDEnveloppe = nombreDEnveloppe,
            Traitement = _coverpageconfig.CoverTraitement,
            TypeDEnveloppe = _coverpageconfig.CoverTypeDEnveloppe,
            TypeDImpression = _coverpageconfig.CoverTypeDImpression,
            PapierCarteColor = _coverpageconfig.XslFoPapierCarteColor,
        };

        return cover;
    }

    public bool Merge(CarteVote c, MetadataBo m)
    {
        Logger.Debug("Merge [Metadata : {0}]", m.FI10NomFichier);

        string imagename = string.Format(_config.ImageCommune, m.NoCommune);
        c.ImageCommune = imagename.FopPath();
        c.ImageCanton = _config.ImageCanton.FopPath();
        c.ImageArrow = _config.ImageArrow.FopPath();
        c.ImageArrowUp = _config.ImageArrowUp.FopPath();

        if (_config.ImageDatamatrixRetour != null)
        {
            c.ImageDatamatrixRetour = _config.ImageDatamatrixRetour.FopPath();
        }

        return true;
    }
}
