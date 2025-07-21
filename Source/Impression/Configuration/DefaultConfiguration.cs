// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Configuration;

using Impression.Enums;
using System.Text;

public class DefaultConfiguration : IConfiguration
{
    private readonly ConfigurationUtil _util;

    public DefaultConfiguration(ConfigurationUtil util)
    {
        _util = util;
    }

    #region IApplicationConfig

    public string BaseCantonConfiguration => _util.StringOrThrow("VCPS.Application.BaseCantonConfiguration");

    public bool Debug => _util.BoolOrDefault("VCPS.Application.Debug", false);

    public bool IgnoreDependencyIntegrity => _util.BoolOrDefault("VCPS.Application.IgnoreDependencyIntegrity", false);

    public string Log4NetConfig => _util.DirOrDefault("VCPS.Application.Log4NetConfig", "{BaseDir}\\Configuration\\Log4net.config");

    public bool OpenDirectory => _util.BoolOrDefault("VCPS.Application.OpenDirectory", true);

    public Canton Canton => _util.EnumOrThrow<Canton>("VCPS.Application.Canton");

    public int EngineNbWorker => _util.IntOrDefault("VCPS.Application.EngineNbWorker", 8);

    public LanguageUi UiLang => _util.EnumOrDefault("VCPS.Application.UiLang", LanguageUi.UserCulture);

    public string MunicipalitiesXml => _util.DirOrThrow("VCPS.Application.MunicipalitiesXml");

    #endregion

    #region IIndexRecordConfig

    public bool IndexRecordUsed => _util.BoolOrDefault("VCPS.IndexRecord.IndexRecordUsed", false);

    public string IndexRecordXml => _util.DirOrDefault("VCPS.IndexRecord.IndexRecordXml", string.Empty);

    #endregion

    #region IDirectoryConfig

    public string BinDir => _util.DirOrDefault("VCPS.Directory.BinDir", ConfigurationUtil.BinDirDefault);

    public string BaseDir => _util.DirOrDefault("VCPS.Directory.BaseDir", ConfigurationUtil.BaseDirDefault);

    public string ThirdPartyDir => _util.DirOrDefault("VCPS.Directory.ThirdPartyDir", ConfigurationUtil.ThirdPartyDirDefault);

    public string ImageDir => _util.DirOrDefault("VCPS.Directory.ImageDir", ConfigurationUtil.ImageDirDefault);

    public string XslDir => _util.DirOrDefault("VCPS.Directory.XslDir", ConfigurationUtil.XslDirDefault);

    public string XslWidgetDir => _util.DirOrDefault("VCPS.Directory.XslWidgetDir", ConfigurationUtil.XslWidgetDirDefault);

    public string ContestDir => _util.DirOrDefault("VCPS.Directory.ContestDir", ConfigurationUtil.ContestDirDefault);

    public string OutputDir => _util.DirOrDefault("VCPS.Directory.OutputDir", ConfigurationUtil.OutputDirDefault);

    public string EncryptedOutputDir => _util.DirOrDefault("VCPS.Directory.EncryptedOutputDir", "{OutputDir}\\Encrypted");

    public string PdfOutputDir => _util.DirOrDefault("VCPS.Directory.PdfOutputDir", "{OutputDir}\\Pdf");

    public string PsOutputDir => _util.DirOrDefault("VCPS.Directory.PsOutputDir", "{OutputDir}\\Ps");

    public string TempDir => _util.DirOrDefault("VCPS.Directory.TempDir", ConfigurationUtil.TempDirDefault);

    public string XslFoTempDir => _util.DirOrDefault("VCPS.Directory.XslFoTempDir", "{TempDir}\\VotingCardFo");

    public string CardXmlTempDir => _util.DirOrDefault("VCPS.Directory.CardXmlTempDir", "{TempDir}\\VotingCardXml");

    public string XslXmlTempDir => _util.DirOrDefault("VCPS.Directory.XslXmlTempDir", "{TempDir}\\VotingCardXmlFo");

    public string PrePsTempDir => _util.DirOrDefault("VCPS.Directory.PrePsTempDir", "{TempDir}\\PrePs");

    public string ZipTempDir => _util.DirOrDefault("VCPS.Directory.ZipTempDir", "{TempDir}\\Zip");

    public string JrePath => _util.DirOrDefault("VCPS.Signature.JrePath", "{3rdpartyDir}\\jdk-21.0.7+6-jre");

    #endregion

    #region ISupervisorConfig

    public bool SignatureEnabled => _util.BoolOrDefault("VCPS.Supervisor.SignatureEnabled", true);

    public bool EncryptionPsExecution => _util.BoolOrDefault("VCPS.Supervisor.EncryptionPsExecution", true);

    public bool EncryptionPdfExecution => _util.BoolOrDefault("VCPS.Supervisor.EncryptionPdfExecution", true);

    #endregion

    #region ISignatureConfig

    public string SignatureKeyStore => _util.DirOrDefault("VCPS.Signature.SignatureKeyStore", "{3rdpartyDir}\\xml-signature-1.4.4.4\\signing_keystore_printing_component.p12");

    public string SignatureKeyStorePassword => _util.DirOrDefault("VCPS.Signature.SignatureKeyStorePassword", "{3rdpartyDir}\\xml-signature-1.4.4.4\\signing_pw_printing_component.txt");

    public string SignatureVerifyXmlSignatureTool => _util.DirOrDefault("VCPS.Signature.SignatureVerifyXmlSignatureTool", "{3rdpartyDir}\\xml-signature-1.4.4.4\\xml-signature-1.4.4.4.jar");

    public string SignatureSignKeyName => _util.StringOrDefault("VCPS.Signature.SignatureSignKeyName", "printing_component");

    public string SignatureLogFile => _util.DirOrDefault("VCPS.Signature.SignatureLogFile", "{BinDir}\\Log\\xml-signature.log");

    #endregion

    #region IElectionsConfig

    public string WriteInsTextDe => _util.StringOrDefault("VCPS.Elections.WriteInsTextDe", "andere wählbare Person {0}");

    public string WriteInsTextFr => _util.StringOrDefault("VCPS.Elections.WriteInsTextFr", "Autre personne éligible {0}");

    public string WriteInsTextIt => _util.StringOrDefault("VCPS.Elections.WriteInsTextIt", "altra persona idonea {0}");

    public string WriteInsTextRm => _util.StringOrDefault("VCPS.Elections.WriteInsTextRm", "Write-in {0}");

    #endregion

    #region IContestMergerConfig

    public int ElectionCandidateSurnameFirstNameMaximumLength => _util.IntOrDefault("VCPS.ContestMerger.ElectionCandidateSurnameFirstNameMaximumLength", int.MaxValue);

    #endregion

    #region IImageMergerConfig

    public string ImageCanton => _util.DirOrThrow("VCPS.ImageMerger.ImageCanton");

    public string ImageMunicipality => _util.DirOrDefault("VCPS.ImageMerger.ImageMunicipality", string.Empty);

    public string ImageMunicipalitySwissAbroad => _util.DirOrDefault("VCPS.ImageMerger.ImageMunicipalitySwissAbroad", string.Empty);

    public string ImageOutgoingMailPriorityA => _util.DirOrDefault("VCPS.ImageMerger.ImageOutgoingMailPriorityA", "file:/{ImageDir}\\Shared\\Postage\\PriorityANewLogo.jpg");

    public string ImageOutgoingMailPriorityB => _util.DirOrDefault("VCPS.ImageMerger.ImageOutgoingMailPriorityB", "file:/{ImageDir}\\Shared\\Postage\\PriorityBNewLogo.jpg");

    public string ImageDatamatrixFileReturnMail => _util.DirOrDefault("VCPS.ImageMerger.ImageDatamatrixFileReturnMail", "");

    public string ImageStartVotingKey => _util.DirOrDefault("VCPS.ImageMerger.ImageStartVotingKey", "file:/{ImageDir}\\Shared\\StartVotingKey.svg");

    public string ImageBallotCastingKey => _util.DirOrDefault("VCPS.ImageMerger.ImageBallotCastingKey", "file:/{ImageDir}\\Shared\\BallotCastingKey.svg");

    public string ImageVoteCastReturnCode => _util.DirOrDefault("VCPS.ImageMerger.ImageVoteCastReturnCode", "file:/{ImageDir}\\Shared\\VoteCastReturnCode.svg");

    public string ImageChoiceReturnCode => _util.DirOrDefault("VCPS.ImageMerger.ImageChoiceReturnCode", "file:/{ImageDir}\\Shared\\ChoiceReturnCode.svg");

    #endregion

    #region IElectorMergerConfig

    public string TextReturnAddress => _util.StringOrDefault("VCPS.ElectorMerger.TextReturnAddress", "");

    public string TextFooter => _util.StringOrDefault("VCPS.ElectorMerger.TextFooter", string.Empty);

    public string TextLegalInformationDE => _util.StringOrDefault("VCPS.ElectorMerger.TextLegalInformationDE", string.Empty);

    public string TextLegalInformationFR => _util.StringOrDefault("VCPS.ElectorMerger.TextLegalInformationFR", string.Empty);

    public string TextLegalInformationIT => _util.StringOrDefault("VCPS.ElectorMerger.TextLegalInformationIT", string.Empty);

    public string TextLegalInformationRM => _util.StringOrDefault("VCPS.ElectorMerger.TextLegalInformationRM", string.Empty);

    public string TextChoiceReturnCodesDE => _util.StringOrDefault("VCPS.ElectorMerger.TextChoiceReturnCodesDE", string.Empty);

    public string TextChoiceReturnCodesFR => _util.StringOrDefault("VCPS.ElectorMerger.TextChoiceReturnCodesFR", string.Empty);

    public string TextChoiceReturnCodesIT => _util.StringOrDefault("VCPS.ElectorMerger.TextChoiceReturnCodesIT", string.Empty);

    public string TextChoiceReturnCodesRM => _util.StringOrDefault("VCPS.ElectorMerger.TextChoiceReturnCodesRM", string.Empty);

    #endregion

    #region IElectorTransformerConfig

    public string TextFingerPrint => _util.StringOrThrow("VCPS.ElectorTransformer.TextFingerPrint");

    public string TextUrlWebSite => _util.StringOrThrow("VCPS.ElectorTransformer.TextUrlWebSite");

    #endregion

    #region IVotingCardConfig

    public string XslFoPageBreakElection => _util.StringOrDefault("VCPS.VotingCard.XslFoPageBreakElection", "*;false");

    public string XslFoPageBreakVote => _util.StringOrDefault("VCPS.VotingCard.XslFoPageBreakVote", "*;false");

    public string EvotingInstructionsTextDe => _util.StringOrDefault("VCPS.VotingCard.EvotingInstructionsTextDe", "Um Ihre Stimme elektronisch abzugeben, folgen Sie bitte den Schritten auf der beigelegten Anleitung. Die Erläuterungen zu den Abstimmungsvorlagen und Wahlen finden Sie im E-Voting-Portal.");

    public string EvotingInstructionsTextFr => _util.StringOrDefault("VCPS.VotingCard.EvotingInstructionsTextFr", "Pour voter par voie électronique, veuillez suivre les étapes indiquées sur le guide ci-joint. Vous trouverez les explications relatives aux objets de votation et aux élections sur le portail de vote électronique.");

    public string EvotingInstructionsTextIt => _util.StringOrDefault("VCPS.VotingCard.EvotingInstructionsTextIt", "Per esprimere il voto in forma elettronica segua per favore i passaggi indicati nella guida allegata. Le spiegazioni relative agli oggetti in votazione e alle elezioni sono disponibili sul portale di voto elettronico.");

    public string EvotingInstructionsTextRm => _util.StringOrDefault("VCPS.VotingCard.EvotingInstructionsTextRm", "Per vuschar sin via electronica suandai per plaschair ils pass inditgads sin l'instrucziun agiuntada. Las explicaziuns dals projects da votaziun e da las elecziuns chattais Vus en il portal dad e-voting.");

    public string EndDatePostalVoteFormatText => _util.StringOrDefault("VCPS.VotingCard.EndDatePostalVoteFormatText", string.Empty);

    public string EvotingOpeningHoursTextDe => _util.StringOrDefault("VCPS.VotingCard.EvotingOpeningHoursTextDe", string.Empty);

    public string EvotingOpeningHoursTextFr => _util.StringOrDefault("VCPS.VotingCard.EvotingOpeningHoursTextFr", string.Empty);

    public string EvotingOpeningHoursTextIt => _util.StringOrDefault("VCPS.VotingCard.EvotingOpeningHoursTextIt", string.Empty);

    public string EvotingOpeningHoursTextRm => _util.StringOrDefault("VCPS.VotingCard.EvotingOpeningHoursTextRm", string.Empty);

    #endregion

    #region IAddressTransformerConfig

    public bool AddressHasSirMme => _util.BoolOrDefault("VCPS.AddressTransformer.AddressHasSirMme", false);

    public bool AddressHasSameLineSirMmeLastNameFirstName => _util.BoolOrDefault("VCPS.AddressTransformer.AddressHasSameLineSirMmeLastNameFirstName", false);

    public bool AddressHasTitle => _util.BoolOrDefault("VCPS.AddressTransformer.AddressHasTitle", false);

    public int MinimumAddressLinesNumber => _util.IntOrDefault("VCPS.AddressTransformer.MinimumAddressLinesNumber", 3);

    public int MaximumAddressLinesNumber => _util.IntOrDefault("VCPS.AddressTransformer.MaximumAddressLinesNumber", 6);

    #endregion

    #region IElectorCsvConfig

    public string CsvCountryAddresses => _util.StringOrDefault("VCPS.ElectorCsv.CsvCountryAddresses", "Impression.Business.Csv.countries_addresses.csv");

    public string CsvCourtesyTitles => _util.StringOrDefault("VCPS.ElectorCsv.CsvCourtesyTitles", "Impression.Business.Csv.courtesy_titles.csv");

    #endregion

    #region IXslTransformerConfig

    public string XsdEmbeddedResourceBallot => _util.StringOrDefault("VCPS.XslTransformer.XsdEmbeddedResourceBallot", "Impression.Business.Xsd.BallotQuestionFormatted.xsd");

    public string XslXml => _util.DirOrThrow("VCPS.XslTransformer.XslXml");

    public Encoding XslXmlEncoding => _util.EncodingOrDefault("VCPS.XslTransformer.XslXmlEncoding", Encoding.UTF8);

    public string XslFo => _util.DirOrThrow("VCPS.XslTransformer.XslFo");

    public Encoding XslFoEncoding => _util.EncodingOrDefault("VCPS.XslTransformer.XslFoEncoding", Encoding.UTF8);

    #endregion

    #region IVotingCardXmlWriterConfig

    public int XslFoPageNumberStartAt => _util.IntOrDefault("VCPS.VotingCardXmlWriter.XslFoPageNumberStartAt", 100000);

    public Encoding CardXmlEncoding => _util.EncodingOrDefault("VCPS.VotingCardXmlWriter.CardXmlEncoding", Encoding.UTF8);

    public bool CardXmlIndent => _util.BoolOrDefault("VCPS.VotingCardXmlWriter.CardXmlIndent", false);

    public bool CardXmlAsync => _util.BoolOrDefault("VCPS.VotingCardXmlWriter.CardXmlAsync", true);

    #endregion

    #region IPostScriptProcessorConfig

    public string PrimaryNumberingRegex => _util.StringOrDefault("VCPS.PostScriptProcessor.PrimaryNumberingRegex", string.Empty);

    public int NumberingReset => _util.IntOrDefault("VCPS.PostScriptProcessor.NumberingReset", 1);

    public string SecondaryNumberingRegex => _util.StringOrDefault("VCPS.PostScriptProcessor.SecondaryNumberingRegex", string.Empty);

    public string ContinuedBackPageRegex => _util.StringOrDefault("VCPS.PostScriptProcessor.ContinuedBackPageRegex", string.Empty);

    public string ContinuedBackPageRemoveRegex => _util.StringOrDefault("VCPS.PostScriptProcessor.ContinuedBackPageRemoveRegex", string.Empty);

    public int ContinuedBackPageRemoveNegativeOffset => _util.IntOrDefault("VCPS.PostScriptProcessor.ContinuedBackPageRemoveNegativeOffset", 0);

    public int ContinuedBackPageRemovePositiveOffset => _util.IntOrDefault("VCPS.PostScriptProcessor.ContinuedBackPageRemovePositiveOffset", 0);

    #endregion

    #region IFopRendererConfig

    public string FopPath => _util.DirOrDefault("VCPS.FopRenderer.FopPath", "{3rdpartyDir}\\fop-2.10\\fop\\fop.bat");

    public string FopXconf => _util.DirOrDefault("VCPS.FopRenderer.FopXconf", "{BaseDir}\\Configuration\\fop.xconf");

    public string FopOpts => _util.StringOrDefault("VCPS.FopRenderer.FopOpts", "-Xmx16g -XX:-UseGCOverheadLimit");

    public string FopPdfReader => _util.StringOrDefault("VCPS.FopRenderer.FopPdfReader", "FoxitPDFReader");

    #endregion

    #region IGsConfig

    public bool GsGeneratePdf => _util.BoolOrDefault("VCPS.Gs.GsGeneratePdf", true);

    public string GsPath => _util.DirOrDefault("VCPS.Gs.GsPath", "{3rdpartyDir}\\gs10051w64\\bin\\gswin64c.exe");

    public string GsArgs => _util.StringOrDefault("VCPS.Gs.GsArgs", "-dCompatibilityLevel=1.4 -sOutputFile={1} -dSAFER -dNOPAUSE -dBATCH -sDEVICE=pdfwrite {0}");

    #endregion

    #region IReportConfig

    public string ReportOutputDir => _util.DirOrDefault("VCPS.Report.ReportOutputDir", "{OutputDir}\\Report");

    public string ReportDeliveryNoteXsl => _util.DirOrDefault("VCPS.Report.ReportDeliveryNoteXsl", "{XslDir}\\DeliveryNote.xsl");

    public string ReportDeliveryNoteXslFo => _util.DirOrDefault("VCPS.Report.ReportDeliveryNoteXslFo", "{XslDir}\\DeliveryNoteFo.xsl");

    public string ReportPrintedCardListXsl => _util.DirOrDefault("VCPS.Report.ReportPrintedCardListXsl", "{XslDir}\\PrintedCardList.xsl");

    public string ReportPrintedCardListXslFo => _util.DirOrDefault("VCPS.Report.ReportPrintedCardListXslFo", "{XslDir}\\PrintedCardListFo.xsl");

    public Encoding ReportEncoding => _util.EncodingOrDefault("VCPS.Report.ReportEncoding", Encoding.UTF8);

    #endregion

    #region IReportMergerConfig

    public string ReportBallotStartText => _util.StringOrDefault("VCPS.ReportMerger.ReportBallotStartText", "Urnengang vom {0}");

    public string ReportComplement => _util.StringOrDefault("VCPS.ReportMerger.ReportComplement", "Erstellt am {0}");

    #endregion

    #region IEncryptionConfig

    public string EncryptionPassword => _util.DirOrDefault("VCPS.Encryption.EncryptionPassword", "{3rdpartyDir}\\file-cryptor-1.4.4.4\\encryption_password.txt");

    public string FileCryptorPath => _util.DirOrDefault("VCPS.Encryption.FileCryptorPath", "{3rdpartyDir}\\file-cryptor-1.4.4.4\\file-cryptor-1.4.4.4-runnable.jar");

    public string FileCryptorJavaOpts => _util.DirOrDefault("VCPS.Encryption.FileCryptorJavaOpts", "5g");

    public int NumberOfConcurrentProcesses => _util.IntOrDefault("VCPS.Encryption.NumberOfConcurrentProcesses", 3);

    #endregion
}
