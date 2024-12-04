using Impression.Bo.EvotingConfig.Register;
using System.Collections.Generic;

namespace Impression.Bo.CarteVote;

public class CarteVote
{
    public int Position { get; set; }
    public CoverPage Coverpage { get; set; }
    public VoterType TypeElecteur { get; set; }

    // Dans le cadre du développement de l’Index-Record de Baumer, nous avons
    // besoins de reprendre des informations de l’électeur (nom, prenom et adresse)
    // dans des propriétés bien distinctes.
    // Par souci de compréhension, nous nous alignons sur la dénomination depuis Gravity.

    /// <summary>
    /// /configuration/register/voter/person/physicalAddress/firstName
    /// </summary>
    public string FirstName { get; set; }
    /// <summary>
    /// /configuration/register/voter/person/physicalAddress/lastName
    /// </summary>
    public string LastName { get; set; }
    /// <summary>
    /// Concaténation des informations: 
    /// /configuration/register/voter/person/physicalAddress
    ///     /street
    ///     /houseNumber
    ///     /dwellingNumber
    /// L’ordre des informations sera repris de la même manière que spécifié dans AdresseGravityTransformer.
    /// </summary>
    public string StreetHouseNumberDwellingNumber { get; set; }
    /// <summary>
    /// /configuration/register/voter/person/physicalAddress
    ///     /postOfficeBoxText
    ///     /postOfficeBoxNumber
    /// </summary>
    public string PostOfficeBox { get; set; }
    /// <summary>
    /// /configuration/register/voter/person/physicalAddress/zipCode
    /// </summary>
    public string ZipCode { get; set; }
    /// <summary>
    /// /configuration/register/voter/person/physicalAddress/town
    /// </summary>
    public string Town { get; set; }
    /// <summary>
    /// /configuration/register/voter/person/physicalAddress/country
    /// </summary>
    public string Country { get; set; }
    /// <summary>
    /// /votingCardList/contest/votingCard/votingCardId
    /// </summary>
    public string VotingCardId { get; set; }

    // Madame ou Monsieur pour la première ligne de l'adresse d'expédition
    public string Genre { get; set; }
    public string NomPrenom { get; set; }

    public string Adresse1 { get; set; }
    public string Adresse2 { get; set; }
    public string Adresse3 { get; set; }
    public string Adresse4 { get; set; }
    public string Adresse5 { get; set; }
    public string Adresse6 { get; set; }
    public string Adresse7 { get; set; }

    /// <summary>
    /// Nécessaire uniquement pour lier les données provenant de la
    /// configuration des communes.
    /// </summary>
    public string NoOfsCommune { get; set; }
    public string PpNpa { get; set; }
    public string CommuneDe { get; set; }

    public string Reference { get; set; }
    public string Droits { get; set; }
    // Titre qui sera inscrit sur la première page des certificats
    // de capacité pour Fribourg et Poste. Le titre change en fonction
    // du nombre de votations et d'élections associé à la carte de vote.
    public string ScrutinDuTitreFrDe { get; set; }
    // Scrutin du XX.XX.XXXX qui sera inscrit sur les CC
    public string ScrutinDu { get; set; }

    public string FingerPrint { get; set; }
    public string CodeBarre { get; set; }
    public string Guichet { get; set; }

    public string CodeValidation { get; set; }
    public string CodeConfirmation { get; set; }
    public string CodeFinalisation { get; set; }
    public string FileImageDir { get; set; }
    public string ImageCommune { get; set; }
    public string ImageCanton { get; set; }
    public string ImageAllerPriority { get; set; }
    public string ImageRetourPriority { get; set; }
    public string ImageDatamatrixRetour { get; set; }
    public string ImageDatamatrixAller { get; set; }

    public string ImageArrow { get; set; }
    public string ImageArrowUp { get; set; }

    public string ImageCodeDInitialisation { get; set; }
    public string ImageCodeDeConfirmation { get; set; }
    public string ImageCodeDeFinalisation { get; set; }
    public string ImageCodeDeVerification { get; set; }

    public string PapierCarteColor { get; set; }
    public bool ElectionLegendeCumulEmplacementDebut { get; set; }

    public List<GroupeVotation> GroupeVotation { get; set; }
    public List<Election> Elections { get; set; }

    public FrankingArea FrankingArea { get; set; }
    public PrioriteAllerEnum PrioriteAller { get; set; }
    // Permet de savoir si le retour du courrier est payé par
    // la commune (en courrier A ou B) ou s'il est au frais de l'expéditeur.
    public PrioriteRetourEnum PrioriteRetour { get; set; }
    public string AdresseDeRetour { get; set; }
    public string Watermark { get; set; }

    // Propriétée ajoutée pour afficher sur le certificat
    // la date de fin du vote par correspondance. Demande propre de Bâle.
    public string DateFinUrneVoteCorrespondance { get; set; }

    public string InformationsLegalesDE { get; set; }
    public string InformationsLegalesFR { get; set; }
    public string InformationsLegalesIT { get; set; }
    public string InformationsLegalesRM { get; set; }

    public string TextVerificationCodesDE { get; set; }
    public string TextVerificationCodesFR { get; set; }
    public string TextVerificationCodesIT { get; set; }
    public string TextVerificationCodesRM { get; set; }

    // Dans le cadre de la gestion des droits Fribourg,
    // nous utilisons les domaines d'influence pour donner
    // la visibilité aux objets votation / élections
    public DomainOfInfluenceBo[] DomaineDInfluence { get; set; }

    public string IndicationVoteElectroniqueDE { get; set; }
    public string IndicationVoteElectroniqueFR { get; set; }
    public string IndicationVoteElectroniqueIT { get; set; }
    public string IndicationVoteElectroniqueRM { get; set; }

    public string DateScrutin { get; set; }

    public string DatesHeuresOuvertureUrneElectroniqueFr { get; set; }
    public string DatesHeuresOuvertureUrneElectroniqueDe { get; set; }

    public string IndicationDateFinUrneVoteElectroniqueDE { get; set; }
    public string IndicationDateFinUrneVoteElectroniqueFR { get; set; }
    public string IndicationDateFinUrneVoteElectroniqueIT { get; set; }
    public string IndicationDateFinUrneVoteElectroniqueRM { get; set; }

    public string DateScrutin_DD_MM_YYYY { get; set; }
    public string DateScrutin_DD_MMMM_YYYY_DE { get; set; }
    public string RefElecteurFribourg { get; set; }

    // Il s'agit du RefElecteurFribourg avec des espaces
    // tous les cinq caractères utilisé pour impressions
    public string RefElecteurPrintStandard { get; set; }

    public string VoterIdentification { get; set; }

    public int NoCommune { get; set; }
    public int NombreEnveloppe { get; set; }
    public string NomFichier { get; set; }

    // Une ou plisieurs lignes de texte libre configurable
    // par commune et par langue.
    public TextLines[] FreeTextLines { get; set; }
    public TextLines[] EvotingHelpdeskInfoTextLines { get; set; }

    public BureauDeVote[] BureauxDeVotes { get; set; }
    public BureauxDeVoteHorairesOuverture BureauxDeVoteHorairesOuverture { get; set; }

    // Ajout de la propriété AnneeDeNaissance pour les besoins
    // des impressions des cartes de vote de démonstration
    // pour La Poste
    public string AnneeDeNaissance { get; set; }

    // Pour récupérer la date d'ouverture et fermeture depuis
    // l'autorisation accordée à l'électeur.
    public string ElecteurAuthorization { get; set; }

    public string FirstPageIndexRecordAbraxas { get; set; }
    public string RemainingPagesIndexRecordAbraxas { get; set; }
    public string FirstPageIndexRecordBaumer { get; set; }
    public string RemainingPagesIndexRecordBaumer { get; set; }
}
