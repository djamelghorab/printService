using Impression.Business.CoverPages;
using Impression.Business.Crypto.Encryption;
using Impression.Business.Crypto.HashVerifier;
using Impression.Business.Crypto.Signature;
using Impression.Business.EvotingConfig;
using Impression.Business.EvotingConfig.Authorizations;
using Impression.Business.EvotingConfig.Contest;
using Impression.Business.EvotingConfig.Elections;
using Impression.Business.EvotingConfig.NameLengthChecker;
using Impression.Business.EvotingConfig.OpeningHours;
using Impression.Business.EvotingConfig.Register;
using Impression.Business.EvotingConfig.Votes;
using Impression.Business.EvotingPrint;
using Impression.Business.Image;
using Impression.Business.IndexRecord;
using Impression.Business.Messages;
using Impression.Business.Municipalities;
using Impression.Business.Render;
using Impression.Business.Render.ContinuedBack;
using Impression.Business.Render.Numbering;
using Impression.Business.Report;
using Impression.Business.Supervisor;
using Impression.Business.Utils;
using Impression.Business.Utils.Code128;
using Impression.Business.Utils.Process;
using Impression.Business.VotingCard;
using Impression.CantonConfiguration;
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
            .AddSingleton<CoverPageBusiness>()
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
            .AddSingleton<DomainOfInfluenceTransformer>()
            .AddSingleton<VotersTransformer>()
            .AddSingleton<DisFileFinder>()
            .AddSingleton<EvotingConfigReader<Generated.EvotingConfig.V60.configuration>>(serviceProvider =>
            {
                return new EvotingConfigReader<Generated.EvotingConfig.V60.configuration>(Encoding.UTF8);
            })
            .AddSingleton<AnswersProvider>()
            .AddSingleton<VotesTransformer>(serviceProvider =>
            {
                return new VotesTransformer(serviceProvider.GetRequiredService<AnswersProvider>(), config.Canton);
            })
            .AddSingleton<ElectionsTransformer>(serviceProvider =>
            {
                return new ElectionsTransformer(config.ElectionWriteInsName);
            })
            .AddSingleton<AuthorizationsTransformer>()
            .AddSingleton<ContestTransformer>()
            .AddSingleton<MunicipalityFileReader>()
            .AddSingleton<IndexRecordFileReader>()
            .AddSingleton<HashVerifier>(serviceProvider => new HashVerifier(config.ThirdPartyDir))
            .AddSingleton<SignatureVerifier>(serviceProvider =>
            {
                return new SignatureVerifier(
                    config,
                    serviceProvider.GetRequiredService<ProcessManager>());
            })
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
                    config.Debug);
            })
            .AddSingleton<ReportWriter>(serviceProvider =>
            {
                return new ReportWriter();
            })
            .AddSingleton<ProgressManager>()
            .AddSingleton<VotingCardXmlWriter>(serviceProvider =>
            {
                return new VotingCardXmlWriter(
                    config,
                    config.Debug);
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
            });

        switch (config.Canton)
        {
            case Enums.Canton.BS:
                AddBS(services, config);
                break;
            case Enums.Canton.GR:
                AddGR(services, config);
                break;
            case Enums.Canton.SwissPost:
                AddSwissPost(services, config);
                break;
            case Enums.Canton.TG:
                AddTG(services, config);
                break;
        }

        return services;
    }

    public static IServiceCollection AddBS(this IServiceCollection services, IConfiguration config)
    {
        return services
            .AddSingleton<VotingCardNumbering>(serviceProvider =>
            {
                return null;
            })
            .AddSingleton<IContinuedBackPage>(serviceProvider =>
            {
                return new ContinuedBackPage(active: true);
            })
            .AddSingleton<IImageMerger>(serviceProvider =>
            {
                return new ImageMergerStandard(config);
            })
            .AddSingleton<IDateTimeFormatter>(serviceProvider =>
            {
                return new DateTimeFormatter_dddd_dd_MMMM_yyyy_HH_mm_DE();
            })
            .AddSingleton<IVoteNumbering>(serviceProvider =>
            {
                return new VoteNumberingByDomainOfInfluence(active: false);
            })
            .AddSingleton<ICandidateNameLengthChecker>(serviceProvider =>
            {
                return new CandidateNameLengthCheckerStandard(active: true, config.ElectionCandidateSurnameFirstNameMaximumLength);
            })
            .AddSingleton<IEvotingEndDateFormatter>(serviceProvider =>
            {
                return new EvotingEndDateFormatterSummerWinterTime(active: false);
            });
    }

    public static IServiceCollection AddGR(this IServiceCollection services, IConfiguration config)
    {
        return services
            .AddSingleton<VotingCardNumbering>(serviceProvider =>
            {
                return null;
            })
            .AddSingleton<IContinuedBackPage>(serviceProvider =>
            {
                return new ContinuedBackPage(active: true);
            })
            .AddSingleton<IImageMerger>(serviceProvider =>
            {
                return new ImageMergerStandard(config);
            })
            .AddSingleton<IDateTimeFormatter>(serviceProvider =>
            {
                return new DateTimeFormatter_dd_MM_yyyy_HH_mm();
            })
            .AddSingleton<IVoteNumbering>(serviceProvider =>
            {
                return new VoteNumberingByDomainOfInfluence(active: false);
            })
            .AddSingleton<ICandidateNameLengthChecker>(serviceProvider =>
            {
                return new CandidateNameLengthCheckerStandard(active: true, config.ElectionCandidateSurnameFirstNameMaximumLength);
            })
            .AddSingleton<IEvotingEndDateFormatter>(serviceProvider =>
            {
                return new EvotingEndDateFormatterSummerWinterTime(active: true);
            });
    }

    public static IServiceCollection AddSwissPost(this IServiceCollection services, IConfiguration config)
    {
        return services
            .AddSingleton<VotingCardNumbering>(serviceProvider =>
            {
                return null;
            })
            .AddSingleton<IContinuedBackPage>(serviceProvider =>
            {
                return new ContinuedBackPage(active: false);
            })
            .AddSingleton<IImageMerger>(serviceProvider =>
            {
                return new ImageMergerSwissPost(config);
            })
            .AddSingleton<IDateTimeFormatter>(serviceProvider =>
            {
                return new DateTimeFormatterBlank();
            })
            .AddSingleton<IVoteNumbering>(serviceProvider =>
            {
                return new VoteNumberingByDomainOfInfluence(active: true);
            })
            .AddSingleton<ICandidateNameLengthChecker>(serviceProvider =>
            {
                return new CandidateNameLengthCheckerStandard(active: false);
            })
            .AddSingleton<IEvotingEndDateFormatter>(serviceProvider =>
            {
                return new EvotingEndDateFormatterSummerWinterTime(active: false);
            });
    }

    public static IServiceCollection AddTG(this IServiceCollection services, IConfiguration config)
    {
        return services
            .AddSingleton<VotingCardNumbering>(serviceProvider =>
            {
                return null;
            })
            .AddSingleton<IContinuedBackPage>(serviceProvider =>
            {
                return new ContinuedBackPage(active: false);
            })
            .AddSingleton<IImageMerger>(serviceProvider =>
            {
                return new ImageMergerStandard(config);
            })
            .AddSingleton<IDateTimeFormatter>(serviceProvider =>
            {
                return new DateTimeFormatter_dddd_dd_MM_yyyy_HH_mm_MEZ_MESZ_DE();
            })
            .AddSingleton<IVoteNumbering>(serviceProvider =>
            {
                return new VoteNumberingByDomainOfInfluence(active: true);
            })
            .AddSingleton<ICandidateNameLengthChecker>(serviceProvider =>
            {
                return new CandidateNameLengthCheckerStandard(active: false);
            })
            .AddSingleton<IEvotingEndDateFormatter>(serviceProvider =>
            {
                return new EvotingEndDateFormatterSummerWinterTime(active: false);
            });
    }
}
