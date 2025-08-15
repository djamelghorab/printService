// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.Crypto.Encryption;
using Impression.Business.Crypto.HashVerifier;
using Impression.Business.Crypto.Signature;
using Impression.Business.DataMatrixCode;
using Impression.Business.EvotingConfig;
using Impression.Business.EvotingConfig.Authorizations;
using Impression.Business.EvotingConfig.Contest;
using Impression.Business.EvotingConfig.DateFormatter;
using Impression.Business.EvotingConfig.Elections;
using Impression.Business.EvotingConfig.NameLengthChecker;
using Impression.Business.EvotingConfig.Register;
using Impression.Business.EvotingConfig.Votes;
using Impression.Business.EvotingPrint;
using Impression.Business.Image;
using Impression.Business.IndexRecord;
using Impression.Business.Messages;
using Impression.Business.Municipalities;
using Impression.Business.Render;
using Impression.Business.Render.ContinuedBack;
using Impression.Business.Render.PageNumbering;
using Impression.Business.Report;
using Impression.Business.Supervisor;
using Impression.Business.Utils;
using Impression.Business.Utils.Code128;
using Impression.Business.Utils.Process;
using Impression.Business.VotingCard;
using Impression.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Text;
using System.Xml;
using System.Xml.Schema;

namespace Impression.Business;

public static class DependencyInjection
{
    public static IServiceCollection AddBusiness(this IServiceCollection services, IConfiguration config)
    {
        services
            .AddSingleton<Language>(serviceProvider =>
            {
                return new Language(config.UiLang);
            })
            .AddSingleton<Code128BConverter>()
            .AddSingleton<ICodeDisplayFormat, CodeDisplayFormat>()
            .AddSingleton<MessageTranslator>(serviceProvider =>
            {
                return new MessageTranslator(config.Canton);
            })
            .AddSingleton<PostScriptProcessor>()
            .AddSingleton<ICsvCountryProvider>(serviceProvider =>
            {
                return new CsvCountryProvider(config.CsvCountryAddresses);
            })
            .AddSingleton<CsvCourtesyTitlesProvider>(serviceProvider =>
            {
                return new CsvCourtesyTitlesProvider(config.CsvCourtesyTitles);
            })
            .AddSingleton<AddressTransformer>()
            .AddSingleton<VotersTransformer>()
            .AddSingleton<DisFileFinder>()
            .AddSingleton<EvotingConfigReader<Generated.EvotingConfig.V70.configuration>>(serviceProvider =>
            {
                return new EvotingConfigReader<Generated.EvotingConfig.V70.configuration>(Encoding.UTF8);
            })
            .AddSingleton<VotesTransformer>()
            .AddSingleton<ElectionsTransformer>()
            .AddSingleton<AuthorizationsTransformer>()
            .AddSingleton<ContestTransformer>()
            .AddSingleton<MunicipalityFileReader>()
            .AddSingleton<IndexRecordFileReader>()
            .AddSingleton<HashVerifier>(serviceProvider => new HashVerifier(config.ThirdPartyDir))
            .AddSingleton<SignatureVerifier>()
            .AddSingleton<Signer>()
            .AddSingleton<EvotingPrintReader>()
            .AddSingleton<EvotingPrintTransformer>()
            .AddSingleton<VotersMerger>()
            .AddSingleton<ContestMerger>()
            .AddSingleton<MunicipalitySearcher>()
            .AddSingleton<MunicipalityMerger>(serviceProvider =>
            {
                return new MunicipalityMerger(
                    config.ImageDir,
                    serviceProvider.GetRequiredService<MunicipalitySearcher>());
            })
            .AddSingleton<IndexRecordCommonMerger>()
            .AddSingleton<IndexRecordAbraxasMerger>()
            .AddSingleton<IndexRecordBaumerMerger>()
            .AddSingleton<IndexRecordMerger>()
            .AddSingleton<VotingCardConfigReader>()
            .AddSingleton<VotingCardConfigMerger>()
            .AddSingleton<ReportMerger>(serviceProvider =>
            {
                return new ReportMerger(
                    config,
                    config,
                    config.Debug);
            })
            .AddSingleton<ReportWriter>()
            .AddSingleton<ProgressManager>()
            .AddSingleton<DynamicDataMatrixCodeWriter>()
            .AddSingleton<VotingCardXmlWriter>(serviceProvider =>
            {
                return new VotingCardXmlWriter(config.Debug);
            })
            .AddSingleton<ProcessManager>()
            .AddSingleton<XmlWriterSettings>(serviceProvider =>
            {
                return new XmlWriterSettings
                {
                    Encoding = config.CardXmlEncoding,
                    Indent = config.CardXmlIndent,
                    Async = config.CardXmlAsync
                };
            })
            .AddSingleton<GhostScriptConverter>(serviceProvider =>
            {
                return new GhostScriptConverter(
                    serviceProvider.GetRequiredService<ProcessManager>(),
                    config.GsPath,
                    config.GsArgs);
            })
            .AddSingleton<CodeMerger>()
            .AddSingleton<ContestValidator>()
            .AddSingleton<XsdSchemaReader>()
            .AddSingleton<XmlSchema>(serviceProvider =>
            {
                return serviceProvider.GetRequiredService<XsdSchemaReader>().Read(config.XsdEmbeddedResourceBallot);
            })
            .AddSingleton<BallotQuestionFormatter>()
            .AddSingleton<XmlResourceResolver>()
            .AddSingleton<XslTransformer>()
            .AddSingleton<FopRenderer>(serviceProvider =>
            {
                return new FopRenderer(
                    serviceProvider.GetRequiredService<ProcessManager>(),
                    config.FopPath,
                    config.FopXconf,
                    config.FopOpts,
                    config.JrePath);
            })
            .AddSingleton<FileEncryptor>()
            .AddSingleton<FileZipper>()
            .AddSingleton<DebugSupervisor>()
            .AddSingleton<StateSupervisor>()
            .AddSingleton<IStateSupervisor>(serviceProvider =>
            {
                IStateSupervisor stateSupervisor = config.Debug
                   ? serviceProvider.GetRequiredService<DebugSupervisor>()
                   : serviceProvider.GetRequiredService<StateSupervisor>();

                return stateSupervisor;
            })
            .AddSingleton<IContinuedBackPage, ContinuedBackPage>()
            .AddSingleton<IPageNumberingProcessor, PageNumberingProcessor>()
            .AddSingleton<ICandidateNameLengthChecker, CandidateNameLengthChecker>()
            .AddSingleton<IImageMerger, ImageMerger>()
            .AddSingleton<IDateTimeFormatter, DateTimeFormatter>()
            .AddSingleton<EvotingConfigFileFilter>()
            .AddSingleton<PasswordComplexity>();

        return services;
    }
}
