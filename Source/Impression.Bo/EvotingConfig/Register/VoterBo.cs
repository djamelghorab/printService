using Impression.Enums;

namespace Impression.Bo.EvotingConfig.Register;

public class VoterBo
{
    public MetadataBo Metadata { get; set; }
    public int Position { get; set; }
    /// <summary>
    /// Utilisé pour Fribourg pour savoir si on a affaire à un
    /// Suisse résident, Suisse étranger ou étranger.
    /// </summary>
    public VoterType VoterType { get; set; }
    /// <summary>
    /// Nécessaire uniquement pour lier les données provenant de la
    /// configuration des communes.
    /// </summary>
    public string MunicipalityId { get; set; }
    public string MunicipalityName { get; set; }

    // 20190308
    // Dans le cadre du développement de l’Index-Record de Baumer, nous avons
    // besoins de reprendre des informations de l’électeur (nom, prenom et adresse)
    // dans des propriétés bien distinctes.
    // Puisque ces informations proviennent de DIS, j’ai choisi de m’aligner sur
    // leur dénomination par souci de compréhension.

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

    public string CourtesyTitle { get; set; }

    public string LastNameFirstName { get; set; }
    public string AddressSpace1 { get; set; }
    public string AddressSpace2 { get; set; }
    public string AddressSpace3 { get; set; }
    public string AddressSpace4 { get; set; }
    public string AddressSpace5 { get; set; }
    public string AddressSpace6 { get; set; }
    public string AddressSpace7 { get; set; }
    public FrankingArea FrankingArea { get; set; }
    public string Authorizations { get; set; }
    public string FingerPrint { get; set; }
    public string EvotingWebSite { get; set; }
    // Les domaines d'influence représentent les droits sur
    // les objets et les élections
    public DomainOfInfluenceBo[] DomainsOfInfluence { get; set; }

    public string VoterIdentification { get; set; }

    // Ajout du champ ReportLastNameFirstName
    // Pour respecter le tri des électeurs dans le rapport d'impression
    // sans toucher l'affichage du nom/prenom dans les cartes de Vote
    public string ReportLastNameFirstName { get; set; }

    // Ajout de la propriété AnneeDeNaissance pour les besoins
    // des impressions des cartes de vote de démonstration
    // pour La Poste
    public string DateOfBirth { get; set; }

    // Pour la gestion des annexes pour les impressions de Fribourg
    // il est nécessaire d'avoir la langue de l'électeur afin de
    // mettre dans l'enveloppe les documents dans sa langue.
    public VoterLanguage LanguageOfCorrespondence { get; set; }

    // Pour récupérer la date d'ouverture et fermeture depuis
    // l'autorisation accordé à l'électeur.
    public string AuthorizationIdentification { get; set; }
}
