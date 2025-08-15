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
    ElectionDisTransformerElectionGroupPositionInvalid,
    ElectionDisTransformerListListOrderOfPrecedenceConversionFailed,

    ElectorDisTransformerLastNameAndFirstNameAreMissing,
    ElectorDisTransformerLastNameIsMissing,
    ElectorDisTransformerFirstNameIsMissing,
    ElectorDisTransformerBelowNameLineIsMissing,

    AddressDisTransformerUnableToUnderstandCodeCountryIso2,
    AddressDisTransformerCourtesyTitleNotFound,
    AddressDisTransformerStreetIsMissing,

    VerifySignatureEvotingConfigCommand_Consume,

    ContestMergerCandidateTypeUnknown,
    CandidateNameLengthCheckerFamilyNameCallNameTooLong,

    FopPsRendererCommandCharacterNotAvailable,
    VotesTransformerIncorrectNumberOfAnswers,

    DynamicDataMatrixIncorrectModuleSize,
    EvotingConfigFileFilter_FilterByVoterType,
}
