using Impression.Bo.EvotingConfig.Register;
using Impression.Enums;
using System.Collections.Generic;

namespace Impression.Bo.VotingCard;

public class VotingCardLayout
{
    public int VoterPosition { get; set; }
    public CoverPage CoverPage { get; set; }
    public VoterType VoterType { get; set; }

    // Dans le cadre du développement de l’Index-Record de Baumer, nous avons
    // besoins de reprendre des informations de l’électeur (nom, prenom et adresse)
    // dans des propriétés bien distinctes.
    // Par souci de compréhension, nous nous alignons sur la dénomination depuis DIS.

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
    /// L’ordre des informations sera repris de la même manière que spécifié dans AddressTransformer.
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

    // Mr. or Mme for the first line of the outgoing mail address
    public string CourtesyTitle { get; set; }
    public string LastNameFirstName { get; set; }

    public string AddressSpace1 { get; set; }
    public string AddressSpace2 { get; set; }
    public string AddressSpace3 { get; set; }
    public string AddressSpace4 { get; set; }
    public string AddressSpace5 { get; set; }
    public string AddressSpace6 { get; set; }
    public string AddressSpace7 { get; set; }

    /// <summary>
    /// Nécessaire uniquement pour lier les données provenant de la
    /// configuration des communes.
    /// </summary>
    public string MunicipalityId { get; set; }
    public string MunicipalityName { get; set; }
    public VoterLanguage[] MunicipalityLanguages { get; set; }

    public string ZipCodeMunicipalityName { get; set; }

    public string Authorizations { get; set; }
    // Titre qui sera inscrit sur la première page des certificats
    // de capacité civique. Le titre change en fonction
    // du nombre de votations et d'élections associé à la carte de vote.
    public string ContestOfFrDe { get; set; }

    public string FingerPrint { get; set; }
    public string Barcode128 { get; set; }
    public string EvotingWebSite { get; set; }

    public string StartVotingKey { get; set; }
    public string BallotCastingKey { get; set; }
    public string VoteCastReturnCode { get; set; }
    public string FileImageDir { get; set; }
    public string ImageMunicipality { get; set; }
    public string ImageCanton { get; set; }
    public string ImageOutgoingMailPriority { get; set; }
    public string ImageReturnMailPriority { get; set; }
    public string ImageDatamatrixFileOutgoingMail { get; set; }
    public string ImageDatamatrixFileReturnMail { get; set; }

    public string ImageArrow { get; set; }

    public string ImageStartVotingKey { get; set; }
    public string ImageBallotCastingKey { get; set; }
    public string ImageVoteCastReturnCode { get; set; }
    public string ImageChoiceReturnCode { get; set; }

    public bool HasElectionLabelAccumulationStartZone { get; set; }

    public List<Vote> Votes { get; set; }
    public List<Election> Elections { get; set; }

    public FrankingArea FrankingArea { get; set; }
    public PriorityType OutgoingMailPriorityType { get; set; }
    // Permet de savoir si le retour du courrier est payé par
    // la commune (en courrier A ou B) ou s'il est au frais de l'expéditeur.
    public ReturnMailType ReturnMail { get; set; }
    public string ReturnAddress { get; set; }
    public string Watermark { get; set; }

    // Propriétée ajoutée pour afficher sur le certificat
    // la date de fin du vote par correspondance. Demande propre de Bâle.
    public string EndDatePostalVote { get; set; }

    public string TextLegalInformationDE { get; set; }
    public string TextLegalInformationFR { get; set; }
    public string TextLegalInformationIT { get; set; }
    public string TextLegalInformationRM { get; set; }

    public string TextChoiceReturnCodesDE { get; set; }
    public string TextChoiceReturnCodesFR { get; set; }
    public string TextChoiceReturnCodesIT { get; set; }
    public string TextChoiceReturnCodesRM { get; set; }

    // Dans le cadre de la gestion des droits Fribourg,
    // nous utilisons les domaines d'influence pour donner
    // la visibilité aux objets votation / élections
    public DomainOfInfluenceBo[] DomainsOfInfluence { get; set; }

    public string EvotingInstructionsTextDe { get; set; }
    public string EvotingInstructionsTextFr { get; set; }
    public string EvotingInstructionsTextIt { get; set; }
    public string EvotingInstructionsTextRm { get; set; }

    public string ContestDate { get; set; }

    public string StartDateEvoteFr { get; set; }
    public string StartDateEvoteDe { get; set; }

    public string EvotingOpeningHoursTextDe { get; set; }
    public string EvotingOpeningHoursTextFr { get; set; }
    public string EvotingOpeningHoursTextIt { get; set; }
    public string EvotingOpeningHoursTextRm { get; set; }

    public string ContestDate_DD_MM_YYYY { get; set; }
    public string ContestDate_DD_MMMM_YYYY_DE { get; set; }
    public string AdditionalInformationValue { get; set; }

    // Il s'agit du AdditionalInformationValue avec des espaces
    // tous les cinq caractères utilisé pour impressions
    public string VotingCardIdFormatted { get; set; }

    public string VoterIdentification { get; set; }

    public int NumberOfEnvelope { get; set; }
    public string EvotingConfigFileName { get; set; }

    // Une ou plisieurs lignes de texte libre configurable
    // par commune et par langue.
    public TextLines[] FreeTextLines { get; set; }
    public TextLines[] EvotingHelpdeskInfoTextLines { get; set; }

    public PollingStation[] PollingStations { get; set; }
    public PollingStationsOpeningHours PollingStationsOpeningHours { get; set; }

    // Ajout de la propriété DateOfBirth pour les besoins
    // des impressions des cartes de vote de démonstration
    // pour La Poste
    public string DateOfBirth { get; set; }

    // Pour récupérer la date d'ouverture et fermeture depuis
    // l'autorisation accordée à l'électeur.
    public string VoterAuthorization { get; set; }

    public string FirstPageIndexRecordAbraxas { get; set; }
    public string RemainingPagesIndexRecordAbraxas { get; set; }
    public string FirstPageIndexRecordBaumer { get; set; }
    public string RemainingPagesIndexRecordBaumer { get; set; }
}
