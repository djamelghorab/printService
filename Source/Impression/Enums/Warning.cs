namespace Impression.Enums;

public enum Warning
{
    VotingCardConfigMergerFormatDateFromDesiredDayFailed,

    MunicipalityMergerMergeOutgoingMailPriorityUnknownOutgoingMailPriority,
    MunicipalityMergerConvertPriorityFailed,

    VotersTransformerUnknownVoterType,
    ElectorDisTransformerVoterIsNull,
    ElectorDisTransformerLangRomanshHasBeenReplacedByFrench,
    AddressDisTransformerAddressesLessThanMinimum,
    AddressDisTransformerAddressesMoreThanMaximum,

    ElectionDisTransformerElectionNumberOfMandateInvalid,
    ElectionDisTransformerListListOrderOfPrecedenceConversionFailed,

    ElectorDisTransformerLastNameAndFirstNameAreMissing,
    ElectorDisTransformerLastNameIsMissing,
    ElectorDisTransformerFirstNameIsMissing,
    ElectorDisTransformerBelowNameLineIsMissing,

    AddressDisTransformerUnableToUnderstandCodeCountryIso2,
    AddressDisTransformerCourtesyTitleNotFound,
    AddressDisTransformerStreetIsMissing,

    ContestMergerCandidateTypeUnknown,
    ContestMergerFamilyNameCallNameTooLong,

    FopPsRendererCommandCharacterNotAvailable,
    VotesTransformerIncorrectNumberOfAnswers,
}
