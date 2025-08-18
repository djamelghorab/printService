// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Register;
using Impression.Bo.VotingCard.Interfaces;
using Impression.Enums;
using System.Collections.Generic;

namespace Impression.Bo.VotingCard;

public class VotingCardLayout
{
    public int VoterPosition { get; set; }
    public VoterType VoterType { get; set; }

    /// <summary>
    /// /configuration/register/voter/person/physicalAddress/firstName
    /// </summary>
    public string FirstName { get; set; }
    /// <summary>
    /// /configuration/register/voter/person/physicalAddress/lastName
    /// </summary>
    public string LastName { get; set; }
    /// <summary>
    /// Concatenation of the information:
    /// /configuration/register/voter/person/physicalAddress
    ///     /street
    ///     /houseNumber
    ///     /dwellingNumber
    /// The order of the information will be reproduced in the same way as specified in AddressTransformer.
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

    public string CourtesyTitle { get; set; }
    public string LastNameFirstName { get; set; }

    public string AddressSpace1 { get; set; }
    public string AddressSpace2 { get; set; }
    public string AddressSpace3 { get; set; }
    public string AddressSpace4 { get; set; }
    public string AddressSpace5 { get; set; }
    public string AddressSpace6 { get; set; }
    public string AddressSpace7 { get; set; }

    public string MunicipalityId { get; set; }
    public string MunicipalityName { get; set; }
    public VoterLanguage[] MunicipalityLanguages { get; set; }

    public string ZipCodeMunicipalityName { get; set; }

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
    public string ImageDataMatrixFileOutgoingMail { get; set; }
    public string ImageDataMatrixFileReturnMail { get; set; }
    public string ReturnDmcWidth { get; set; }
    public string OutgoingDmcWidth { get; set; }

    public string ImageStartVotingKey { get; set; }
    public string ImageBallotCastingKey { get; set; }
    public string ImageVoteCastReturnCode { get; set; }
    public string ImageChoiceReturnCode { get; set; }


    public List<IVoteElection> VoteElections { get; set; }

    public FrankingArea FrankingArea { get; set; }
    public PriorityType OutgoingMailPriorityType { get; set; }
    public string ReturnMail { get; set; }
    public string ReturnAddress { get; set; }
    public LanguageLabels TextFooter { get; set; } = new LanguageLabels();

    public string EndDatePostalVote { get; set; }

    public DomainOfInfluenceBo[] DomainsOfInfluence { get; set; }

    public LanguageLabels EvotingInstructionsText { get; set; } = new LanguageLabels();
    public LanguageLabels EvotingOpeningHoursText { get; set; } = new LanguageLabels();
    public LanguageLabels EvotingClosingHoursText { get; set; } = new LanguageLabels();

    public string ContestDate_DD_MM_YYYY { get; set; }
    public string ContestDate_DD_MMMM_YYYY_DE { get; set; }

    /// <summary>
    /// Voting card ID formatted with spaces every five characters.
    /// </summary>
    public string VotingCardIdFormatted { get; set; }

    public string VoterIdentification { get; set; }
    public VoterLanguage LanguageOfCorrespondance { get; set; }

    public int NumberOfEnvelope { get; set; }
    public string EvotingConfigFileName { get; set; }

    /// <summary>
    /// One or more lines of free text configurable by municipality and by language
    /// </summary>
    public TextLines[] FreeTextLines { get; set; }
    public TextLines[] EvotingHelpdeskInfoTextLines { get; set; }

    public PollingStation[] PollingStations { get; set; }
    public PollingStationsOpeningHours PollingStationsOpeningHours { get; set; }

    /// <summary>
    /// Allows retrieving the opening and closing date from the authorization granted to the voter.
    /// </summary>
    public string VoterAuthorization { get; set; }

    public string FirstPageIndexRecordAbraxas { get; set; }
    public string RemainingPagesIndexRecordAbraxas { get; set; }
    public string FirstPageIndexRecordBaumer { get; set; }
    public string RemainingPagesIndexRecordBaumer { get; set; }
}
