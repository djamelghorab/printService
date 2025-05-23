// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Enums;

namespace Impression.Bo.EvotingConfig.Register;

public class VoterBo
{
    public MetadataBo Metadata { get; set; }
    public int Position { get; set; }
    public VoterType VoterType { get; set; }
    public string MunicipalityId { get; set; }
    public string MunicipalityName { get; set; }

    /// <summary>
    /// /configuration/register/voter/person/physicalAddress/firstName
    /// </summary>
    public string FirstName { get; set; }
    /// <summary>
    /// /configuration/register/voter/person/physicalAddress/lastName
    /// </summary>
    public string LastName { get; set; }
    /// <summary>
    /// Concatanate multiple fields: 
    /// /configuration/register/voter/person/physicalAddress
    ///     /street
    ///     /houseNumber
    ///     /dwellingNumber
    /// The order of the information will be the same as specified in AddressTransformer.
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
    public string FingerPrint { get; set; }
    public string EvotingWebSite { get; set; }
    // The domains of influence represent the rights over objects and elections
    public DomainOfInfluenceBo[] DomainsOfInfluence { get; set; }

    public string VoterIdentification { get; set; }

    // Added the field ReportLastNameFirstName
    // To respect the sorting of voters in the print report
    // without affecting the display of last/first name on the voting cards
    public string ReportLastNameFirstName { get; set; }

    public VoterLanguage LanguageOfCorrespondance { get; set; }

    // To retrieve the opening and closing date from
    // the authorization granted to the voter.
    public string AuthorizationIdentification { get; set; }
}
