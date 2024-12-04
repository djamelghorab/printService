namespace Impression.Enums;

public enum ErrorEnum
{
    /// <summary>
    ///  Les ErrorEnum sont utilisées aussi comme ExitCode dans la console.
    ///  Pour la console : 0 = success, 1+ = error
    ///  Nous commencons donc la numérotation à 1
    /// </summary>
    ErrorsOnlyForDesign = 1,

    FopPsRendererCommandConsumeExecutionErrorException,
    FopPsRendererCommandConsumeExecutionErrorFinished,
    FopPsRendererCommandConsumeRenderError,
    FopPsRendererCommandConsumeFontNotInstalled,
    FopPsRendererCommandConsumeFontNotFound,

    GsConverterCommandConsumeExecutionErrorException,
    GsConverterCommandConsumeExecutionErrorFinished,
    GsConverterCommandConsumeRenderError,

    ReportGsConverterCommandConsumeExecutionErrorException,
    ReportGsConverterCommandConsumeExecutionErrorFinished,
    ReportGsConverterCommandConsumeRenderError,

    PsPostProcessorCommandMiseSousPliNotRendered,
    PsPostProcessorCommandPsFileNotFound,

    ReportEncryptionCommandConsumeExecutionErrorException,
    ReportEncryptionCommandConsumeExecutionErrorFinished,

    ZipperCommandConsumeElecteurDatFileCounterNotSet,
    ZipperCommandFailed,

    AxCryptCommandConsumeExecutionError,
    AxCryptCommandConsumeExecutionException,

    ReportElecteursMergerCommandElecteursNull,

    ExceptionCommandConsumeInvalidUse,

    ReportRenderCommandConsumeRenderError,
    ReportRenderCommandConsumeExecutionErrorException,
    ReportRenderCommandConsumeExecutionErrorFinished,

    SupervisorElecteurDatFilePsCryptedCommandChangeStateEnumKO,
    SupervisorElecteurDatFilePdfCryptedCommandChangeStateEnumKO,

    SupervisorElecteurDatFilePdfRenderedCommandChangeStateEnumKO,

    ProcessInputVoterCommandChangeStateEnumKO,

    SupervisorElecteurDatFileRenderedCommandChangeStateEnumKO,

    SupervisorElecteurDatFilePsSignedCommandChangeStateEnumKO,
    SupervisorElecteurDatFilePdfSignedCommandChangeStateEnumKO,

    SupervisorElecteurDatFileTransformedCommandChangeStateEnumKO,

    SupervisorElecteurDatFilePsZippedCommandChangeStateEnumKO,
    SupervisorElecteurDatFilePdfZippedCommandChangeStateEnumKO,

    SupervisorElecteurDatFileFinishedCommandChangeStateEnumKO,

    LetterIdBuilderFribourgConsumeInvalidNRF,
    LetterIdBuilderFribourgConsumeInvalidIdKDP,
    LetterIdBuilderFribourgConsumeInvalidDateScrutin,
    LetterIdBuilderFribourgConsumeInvalidRefElecteurFribourg,
    LetterIdBuilderFribourgConsumeInvalidProduitTraitement,

    ScrutinMergerTypeOfElectionFailed,
    ScrutinMergerCenteredTypeFailed,
    ScrutinMergerCandidatsGravityInvalidCumul,
    ScrutinMergerCandidatsGravityInvalidCandidatDefinition,
    ScrutinMergerListeCandidatsBlancsNotComplete,
    ScrutinMergerDomaineDInfluenceNotFound,
    ScrutinMergerListeVideCandidatsBlancsListeVideCandidatsBlancsNotFound,
    ScrutinXmlEntitiesAndStylingTransformerXmlValidNotWellFormedException,
    ScrutinXmlEntitiesAndStylingTransformerXmlValidXsdValidationFailed,
    ScrutinMergerCandidatTypeTryParseFailed,

    ScrutinReaderErrorParsingXmlDocument,

    CodeDisplayFormatInvalidStartVotingKeySize,
    CodeDisplayFormatInvalidBallotCastingKeySize,
    CodeDisplayFormatInvalidVoteCastReturnCodeSize,

    ImageMergerStandardNoOfsCommuneIsNullOrEmpty,

    ImpressionEngineAddCommandDuplicateConsumer,
    ImpressionEngineAddCommandMissingConsumer,
    ImpressionEngineConsumeException,
    ImpressionEngineConsumeUnknownConsumer,

    SupervisorStartDictionnaryCollision,

    CodeMergerReturnCodeOptionidNotFound,
    CodeMergerMergeListeCode1OptionIdNotFound,
    CodeMergerMergeCandidatCode1OptionIdNotFound,
    CodeMergerMergeVoterIdNotFound,

    ProcessManagerRunException,

    VoterIdGeneratorPersonIdCategoryNullOrEmpty,
    VoterIdGeneratorPersonIdNullOrEmpty,

    CodeIndexAddVoterIndexAlreadyExists,
    CodeIndexAddOptionIndexAlreadyExists,
    CodeIndexIndexMismatch,

    ElecteurDatSplitterNombreFichierAEcrireNbElecteurMaxTooShort,
    ElecteurDatSplitterSeparateNombreEnveloppeInegaux,
    ElecteurDatSplitterTryDeterminerPositionLigneHeaderFail,
    ElecteurDatSplitterTryCompterNombreEnveloppeFail,
    ElecteurDatSplitterTryLireNombreEnveloppeMetadataFail,

    MiseSousPliConfigReaderReadLanguesFailed,

    ScrutinValidatorValidNeitherElectionNorVotation,

    CommunesFileReaderTransformDuplicateKey,

    CommuneMergerMergeCommuneNotFound,
    CommuneMergerMergePrioriteAllerDataDoesNotContainFrankingArea,
    CommuneMergerMergeFrankingAreaParseFrankingAreaEnumFailed,
    CommuneSearcherGetCommuneNonexistantKey,

    DatamatrixWriterRunException,

    XsdSchemaReaderCtorInvalidXsd,

    VerifySignatureEvotingPrintCommandConsumeVerifyFailed,
    VerifySignatureVotingConfigCommandConsumeVerifyFailed,
    SignatureVerifierFileNotExists,
    SignerFileNotExists,


    EvotingPrintReaderFileNotFound,

    ProcessInputEvotingPrintCommandReadReturnNull,
    ProcessInputEvotingPrintCommandTransformReturnEmpty,
    ProcessInputEvotingPrintCommandIndexReturnEmpty,
    EvotingPrintTransformerCommandConsumeNullElectionEvent,

    TransformDataCommandNullContest,
    TransformDataCommandNullCommunes,
    TransformDataCommandNullCarteVoteConfig,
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

    ElecteurGravityTransformerTransformConfigurationNull,
    ElecteurGravityTransformerTransformConfigurationRegisterNull,
    ElecteurGravityTransformerFrankingAreaFailed,

    ScrutinGravityTransformerTransformConfigurationNull,

    VotationGravityTransformerReponseUnknownResponse,
    VotationGravityTransformerObjetsBallotPositionInvalid,
    VotationGravityTransformerObjetsVariantBallotQuestionNull,
    VotationGravityTransformerObjetsVariantBallotInvalidQuestion,

    ElectionGravityTransformerGetCenteredTypeFailed,
    ElectionGravityTransformerListesCenteredTypeUnknown,
    ElectionGravityTransformerListeElectionIdentificationNull,
    ElectionGravityTransformerListeListIdentificationNull,
    ElectionGravityTransformerCreateWriteInsListeVideCandidatsBlancsNotExists,

    GravityCercleElectoralCommunalTransformerCercleElectoralCommunalManyCercleElectoralCommunalFound,
    AxCryptCryptRunStdError,
    AxCryptCryptExitStdError,

    ImageMergerPosteCtorImageCantonNull,
    ImageMergerPosteCtorImageAllerPriorityANull,
    ImageMergerPosteCtorImageRetourNePasAffranchirPayeeSuisseANull,

    ImageMergerStandardCtorImageCantonNull,
    ImageMergerStandardCtorImageCommuneNull,
    ImageMergerStandardCtorImageAllerPriorityANull,
    ImageMergerStandardCtorImageAllerPriorityBNull,
    ImageMergerStandardCtorImageRetourVeuillezAffranchirNull,
    ImageMergerStandardCtorImageRetourNePasAffranchirANull,
    ImageMergerStandardCtorImageRetourNePasAffranchirPayeeSuisseANull,
    ImageMergerStandardCtorImageRetourNePasAffranchirPayeeSuisseBNull,
    ImageMergerStandardCtorImageRetourDiePostECRNePasAffranchirNull,

    CarteVoteConfigReaderReadXslFoPageBreakVoteElectionConfigOddValues,
    CarteVoteConfigReaderReadXslFoPageBreakVoteElectionConfigTryParseError,

    DecryptorDecryptArgumentNull,
    DecryptorDecryptDecryptFailed,
    ConfigurationUtilGetCantonConfigurationCantonInvalid,
    ConfigurationUtilGetCantonConfigurationCantonNotConfigured,

    IndexRecordMergerGetCommuneNonexistantKey,

    CarteVoteXmlWriterRawXmlContentNotWellFormed,

    SignatureVerifierCommandVerifySignature,
    HashVerifierDependencyHasNotBeenVerified,
    ImpressionVerifySoftwareIntegrity,

    DisFileFinderDirectoryNotFound,
    DisFileFinderFileNotFound,
    DisFileFinderIncorrectFilesQuantity,
    SupervisorChangeStateError,
}
