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
    public VoterType TypeElecteur { get; set; }
    /// <summary>
    /// Nécessaire uniquement pour lier les données provenant de la
    /// configuration des communes.
    /// </summary>
    public string NoOfsCommune { get; set; }
    // 20190308
    // Dans le cadre du développement de l’Index-Record de Baumer, nous avons
    // besoins de reprendre des informations de l’électeur (nom, prenom et adresse)
    // dans des propriétés bien distinctes.
    // Puisque ces informations proviennent de gravity, j’ai choisi de m’aligner sur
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

    public string Exp1Civilite { get; set; }


    public string NomPrenom { get; set; }
    public string Adresse1 { get; set; }
    public string Adresse2 { get; set; }
    public string Adresse3 { get; set; }
    public string Adresse4 { get; set; }
    public string Adresse5 { get; set; }
    public string Adresse6 { get; set; }
    public string Adresse7 { get; set; }
    public FrankingArea FrankingArea { get; set; }
    public string ScrutinDu { get; set; }
    public string RefElecteur { get; set; }
    public string Ville2 { get; set; }
    public string Droit { get; set; }
    public string Finger { get; set; }
    public string Vote { get; set; }
    // Les domaines d'influence représentent les droits sur
    // les objets et les élections
    public DomainOfInfluenceBo[] DomaineDInfluence { get; set; }

    // Champs ajoutés pour les impressions Fribourg
    public string RefElecteurFribourg { get; set; }

    // Champ ajouté pour les impressions fribourg-gravity et ECH
    public string VoterIdentification { get; set; }

    // Ajout du champ ReportNomPrenom
    // Pour respecter le tri des électeurs dans le rapport d'impression
    // sans toucher l'affichage du nom/prenom dans les cartes de Vote
    public string ReportNomPrenom { get; set; }

    // Ajout de la propriété AnneeDeNaissance pour les besoins
    // des impressions des cartes de vote de démonstration
    // pour La Poste
    public string AnneeDeNaissance { get; set; }

    // Pour la gestion des annexes pour les impressions de Fribourg
    // il est nécessaire d'avoir la langue de l'électeur afin de
    // mettre dans l'enveloppe les documents dans sa langue.
    public LangueEnum Langue { get; set; }

    // Pour récupérer la date d'ouverture et fermeture depuis
    // l'autorisation accordé à l'électeur.
    public string AuthorizationIdentification { get; set; }
}
