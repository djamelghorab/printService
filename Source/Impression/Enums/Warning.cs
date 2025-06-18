// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Enums;

public enum Warning
{
    VotingCardConfigMergerFormatDateFromDesiredDayFailed,

    MunicipalityMergerMergeOutgoingMailPriorityUnknownOutgoingMailPriority,
    MunicipalityMergerConvertPriorityFailed,

    VotersTransformerUnknownVoterType,
    ElectorDisTransformerVoterIsNull,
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
    CandidateNameLengthCheckerStandardFamilyNameCallNameTooLong,

    FopPsRendererCommandCharacterNotAvailable,
    VotesTransformerIncorrectNumberOfAnswers,
}
