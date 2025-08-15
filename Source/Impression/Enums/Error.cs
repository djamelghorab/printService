// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Enums;

public enum Error
{
    /// <summary>
    ///  The errors are also used as ExitCode in the console.
    ///  For the console: 0 = success, 1+ = error
    ///  Therefore, we start numbering at 1
    /// </summary>
    ErrorsOnlyForDesign = 1,

    FopPsRendererCommandConsumeExecutionErrorException,
    FopPsRendererCommandConsumeExecutionErrorFinished,
    FopPsRendererCommandConsumeRenderError,
    FopPsRendererCommandConsumeFontNotInstalled,
    FopPsRendererCommandConsumeFontNotFound,

    GhostScriptConverterCommandConsumeExecutionErrorException,
    GhostScriptConverterCommandConsumeExecutionErrorFinished,
    GhostScriptConverterCommandConsumeRenderError,

    ReportGhostScriptConverterCommandConsumeExecutionErrorException,
    ReportGhostScriptConverterCommandConsumeExecutionErrorFinished,
    ReportGhostScriptConverterCommandConsumeRenderError,

    PsPostProcessorCommandEnvelopeStuffingNotRendered,
    PsPostProcessorCommandPsFileNotFound,

    ReportEncryptionException,
    ReportEncryptionError,

    GenerateReportEvotingConfigFileCounterNotSet,
    ZipperCommandFailed,

    ReportElectorsMergerCommandElectorsNull,

    ReportRenderCommandConsumeRenderError,
    ReportRenderCommandConsumeExecutionErrorException,
    ReportRenderCommandConsumeExecutionErrorFinished,

    ContestMergerTypeOfElectionFailed,
    ContestMergerCenteredTypeFailed,
    ContestMergerCandidatesDisInvalidAccumulation,
    ContestMergerCandidatesDisInvalidCandidateDefinition,
    ContestMergerListBlankCandidatesNotComplete,
    ContestMergerDomainOfInfluenceNotFound,
    ContestMergerBlankCandidatesEmptyListBlankCandidatesEmptyListNotFound,
    ContestXmlEntitiesAndStylingTransformerXmlValidNotWellFormedException,
    ContestXmlEntitiesAndStylingTransformerXmlValidXsdValidationFailed,
    ContestMergerCandidateTypeTryParseFailed,

    CodeDisplayFormatInvalidStartVotingKeySize,
    CodeDisplayFormatInvalidBallotCastingKeySize,
    CodeDisplayFormatInvalidVoteCastReturnCodeSize,

    ImageMergerMunicipalityIdIsNullOrEmpty,

    VcpsEngineAddCommandDuplicateConsumer,
    VcpsEngineConsumeException,
    VcpsEngineConsumeUnknownConsumer,

    StateSupervisorStartDictionnaryCollision,

    CodeMergerReturnCodeOptionidNotFound,
    CodeMergerMergeListCode1OptionIdNotFound,
    CodeMergerMergeCandidateCode1OptionIdNotFound,
    CodeMergerMergeVoterIdNotFoundInIndex,

    ProcessManagerRunException,

    CodeIndexAddVotingCardIndexAlreadyExists,
    CodeIndexAddCodeIdentifierIndexAlreadyExists,
    CodeIndexIndexMismatch,

    ContestValidatorValidNeitherElectionNorVote,

    MunicipalityFileReaderTransformDuplicateKey,

    MunicipalityMergerMergeMunicipalityNotFound,
    MunicipalityMergerMergeOutgoingMailPriorityDataDoesNotContainFrankingArea,
    MunicipalityMergerFrankingAreaParseFrankingAreaEnumFailed,
    MunicipalitySearcherGetMunicipalityNonExistentKey,

    XsdSchemaReaderCtorInvalidXsd,

    VerifySignatureEvotingPrintCommandConsumeVerifyFailed,
    VerifySignatureVotingConfigCommandConsumeVerifyFailed,
    SignatureVerifierFileNotExists,
    SignerFileNotExists,


    EvotingPrintReaderFileNotFound,

    ProcessInputEvotingPrintCommandReadReturnNull,
    ProcessInputEvotingPrintCommandTransformReturnEmpty,
    ProcessInputEvotingPrintCommandIndexReturnEmpty,

    TransformDataCommandNullContest,
    TransformDataCommandNullMunicipalities,
    TransformDataCommandNullVotingCardConfig,
    TransformDataCommandNullCodeIndex,
    TransformDataCommandNullIndexRecord,

    EvotingPrintTransformerTransformVotingCardListNull,
    EvotingPrintTransformerTransformVotingCardListContestNull,
    EvotingPrintTransformerTransformVotingCardListContestContestIdentificationNull,
    EvotingPrintTransformerTransformVotingCardListContestVotingCardVotingCardIdNull,
    EvotingPrintTransformerTransformVotingCardListContestVotingCardStartVotingKeyNull,
    EvotingPrintTransformerTransformVotingCardListContestVotingCardBallotCastingKeyNull,
    EvotingPrintTransformerTransformVotingCardListContestVotingCardVoteCastCodeNull,
    EvotingPrintTransformerTransformVotingCardListContestVotingCardElectionListAndCandidateNull,
    EvotingPrintTransformerTransformVotingCardListContestVotingCardElectionCandidateChoiceCodeNull,
    EvotingPrintTransformerTransformVotingCardVoterIdentificationNull,
    EvotingPrintTransformerTransformVotingCardListContestVotingCardVoteQuestionNull,
    EvotingPrintTransformerTransformVotingCardListContestVotingCardVoteQuestionAnswerNull,

    ElectorDisTransformerTransformConfigurationNull,
    ElectorDisTransformerTransformConfigurationRegisterNull,
    ElectorDisTransformerFrankingAreaFailed,

    ContestDisTransformerTransformConfigurationNull,

    VotesTransformerObjectsVotePositionInvalid,
    VotesTransformerObjectsBallotPositionInvalid,
    VotesTransformerObjectsVariantBallotQuestionNull,
    VotesTransformerObjectsVariantBallotInvalidQuestion,

    ElectionDisTransformerGetCenteredTypeFailed,
    ElectionDisTransformerListsCenteredTypeUnknown,
    ElectionDisTransformerListElectionIdentificationNull,
    ElectionDisTransformerListListIdentificationNull,
    ElectionDisTransformerCreateWriteInsEmptyListCandidatesNotExists,

    FileEncryptorEncryptRunStdError,
    FileEncryptorCryptExitStdError,
    FileEncryptorFileNotExists,
    FileEncryptorPasswordNull,
    FileEncryptorPasswordTooShort,
    FileEncryptorPasswordTooLong,
    FileEncryptorPasswordNoUpperChar,
    FileEncryptorPasswordNoLowerChar,
    FileEncryptorPasswordNoSpecialChar,
    FileEncryptorPasswordNoDigit,

    VotingCardEncryptionError,
    VotingCardEncryptionException,

    ImageMergerImageCantonNull,
    ImageMergerImageMunicipalityNull,
    ImageMergerImageOutgoingMailPriorityANull,
    ImageMergerImageOutgoingMailPriorityBNull,

    VotingCardConfigReaderReadXslFoPageBreakVoteElectionConfigOddValues,
    VotingCardConfigReaderReadXslFoPageBreakVoteElectionConfigTryParseError,

    ConfigurationUtilGetCantonConfigurationCantonInvalid,
    ConfigurationUtilGetCantonConfigurationCantonNotConfigured,

    IndexRecordMergerGetMunicipalityNonexistentKey,

    VotingCardXmlWriterRawXmlContentNotWellFormed,

    SignatureVerifierCommandVerifySignature,
    HashVerifierDependencyHasNotBeenVerified,
    VcpsVerifySoftwareIntegrity,

    DisFileFinderDirectoryNotFound,
    DisFileFinderFileNotFound,
    DisFileFinderIncorrectFilesQuantity,
    DisFileFinderIncorrectFileName,
    StateSupervisorChangeStateError,
    ReadInputContestCommandContestIsNull,
    FileEncryptorException,
    UriExtensions_OpenFileExplorer,
    VotersTransformerLanguageOfCorrespondanceUnknown,
    ElectionsTransformerCandidatePartyCentered,
    VotingCardXmlWriterWriteVoteElections,

    DynamicDataMatrixOutgoingSenderInvoiceReferenceNumberInvalid,
    DynamicDataMatrixReturnSenderInvoiceReferenceNumberInvalid,
    DynamicDataMatrixVotingCardIdInvalid,

    DateTimeFormatter_Format,
    ConfigurationEditor_SetBaseCantonConfiguration,
    VerifySignatureEvotingConfigCommand_Consume,
}
