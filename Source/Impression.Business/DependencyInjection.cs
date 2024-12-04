using Impression.Business.Communes;
using Impression.Business.Configuration;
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
using Impression.Business.Render;
using Impression.Business.Render.ContinuedBackPage;
using Impression.Business.Report;
using Impression.Business.Supervisor;
using Impression.Business.Utils;
using Impression.Business.Utils.Code128;
using Impression.Business.Utils.Process;
using Impression.Business.VotingCard;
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
            .AddConfiguration(config)
            .AddScoped<Language>(sp =>
            {
                return new Language(config.UiLang);
            })
            .AddScoped<Code128BConverter>()
            .AddScoped<ICodeDisplayFormat, CodeDisplayFormat>()
            .AddScoped<MessageTranslator>(sp =>
            {
                return new MessageTranslator(config.Canton);
            })
            .AddScoped<PsPostProcessor>()
            .AddScoped<ICsvCountryProvider>(sp =>
            {
                return new CsvCountryProvider(config.CsvCountryAdresses);
            })
            .AddScoped<CsvPolitessesProvider>(sp =>
            {
                return new CsvPolitessesProvider(config.CsvPolitesses);
            })
            .AddScoped<AddressTransformer>()
            .AddScoped<DomainOfInfluenceTransformer>()
            .AddScoped<VotersTransformer>()
            .AddScoped<DisFileFinder>()
            .AddScoped<EvotingConfigReader<Generated.EvotingConfig.V60.configuration>>(sp =>
            {
                return new EvotingConfigReader<Generated.EvotingConfig.V60.configuration>(Encoding.UTF8);
            })
            .AddScoped<ReponsesProvider>()
            .AddScoped<VotesTransformer>(sp =>
            {
                return new VotesTransformer(sp.GetRequiredService<ReponsesProvider>(), config.Canton);
            })
            .AddScoped<ElectionsTransformer>(sp =>
            {
                return new ElectionsTransformer(config.ElectionWriteInsName);
            })
            .AddScoped<AuthorizationsTransformer>()
            .AddScoped<ContestTransformer>()
            .AddScoped<CommunesFileReader>()
            .AddScoped<IndexRecordFileReader>()
            .AddScoped<HashVerifier>(sp => new HashVerifier(config.ThirdPartyDir))
            .AddScoped<SignatureVerifier>(sp =>
            {
                return new SignatureVerifier(
                    config,
                    sp.GetRequiredService<ProcessManager>());
            })
            .AddScoped<Signer>()
            .AddScoped<EvotingPrintReader>()
            .AddScoped<EvotingPrintTransformer>()
            .AddScoped<VotersMerger>()
            .AddScoped<ContestMerger>()
            .AddScoped<CommuneSearcher>()
            .AddScoped<CommuneMerger>(sp =>
            {
                return new CommuneMerger(
                    config.ImageDir,
                    sp.GetRequiredService<CommuneSearcher>());
            })
            .AddScoped<IndexRecordCommonMerger>()
            .AddScoped<IndexRecordAbraxasMerger>()
            .AddScoped<IndexRecordBaumerMerger>()
            .AddScoped<IndexRecordMerger>()
            .AddScoped<CarteVoteConfigReader>()
            .AddScoped<CarteVoteConfigMerger>()
            .AddScoped<ReportMerger>(sp =>
            {
                return new ReportMerger(
                    config,
                    config.Debug);
            })
            .AddScoped<ReportWriter>(sp =>
            {
                return new ReportWriter();
            })
            .AddScoped<ProgressManager>()
            .AddScoped<CarteVoteXmlWriter>(sp =>
            {
                return new CarteVoteXmlWriter(
                    config,
                    config.Debug);
            })
            .AddScoped<ProcessManager>()
            .AddScoped<XmlWriterSettings>(sp =>
            {
                return new XmlWriterSettings
                {
                    Encoding = config.CarteXmlEncoding,
                    Indent = config.CarteXmlIndent,
                    Async = config.CarteXmlAsync
                };
            })
            .AddScoped<GsConverter>(sp =>
            {
                return new GsConverter(
                    sp.GetRequiredService<ProcessManager>(),
                    config.GsPath,
                    config.GsArgs);
            })
            .AddScoped<CodeMerger>()
            .AddScoped<ContestValidator>()
            .AddScoped<XsdSchemaReader>()
            .AddScoped<XmlSchema>(sp =>
            {
                return sp.GetRequiredService<XsdSchemaReader>().Read(config.XsdEmbeddedResourceBallot);
            })
            .AddScoped<BallotQuestionFormatter>()
            .AddScoped<Decryptor>()
            .AddScoped<XmlResourceResolver>()
            .AddScoped<XslTransformer>()
            .AddScoped<FopRenderer>(sp =>
            {
                return new FopRenderer(
                    sp.GetRequiredService<ProcessManager>(),
                    config.FopPath,
                    config.FopXconf,
                    config.FopOpts,
                    config.JrePath);
            })
            .AddScoped<AxCrypt>()
            .AddScoped<FileZipper>()
            .AddScoped<DebugSupervisor>()
            .AddScoped<Supervisor.Supervisor>()
            .AddScoped<ISupervisor>(sp =>
            {
                ISupervisor supervisor = config.Debug
                   ? sp.GetRequiredService<DebugSupervisor>()
                   : sp.GetRequiredService<Supervisor.Supervisor>();

                return supervisor;
            });

        switch (config.Canton)
        {
            case Enums.CantonEnum.BaleVille:
                AddBaleVille(services, config);
                break;
            case Enums.CantonEnum.Grisons:
                AddGrisons(services, config);
                break;
            case Enums.CantonEnum.Poste:
                AddPoste(services, config);
                break;
            case Enums.CantonEnum.Thurgovie:
                AddThurgovie(services, config);
                break;
        }

        return services;
    }

    public static IServiceCollection AddBaleVille(this IServiceCollection services, IConfiguration config)
    {
        return services
            .AddScoped<NumerotationCertificat>(sp =>
            {
                return null;
            })
            .AddScoped<IContinuedBackPage>(sp =>
            {
                return new ContinuedBackPageLineChecker(active: true);
            })
            .AddScoped<IImageMerger>(sp =>
            {
                return new ImageMergerStandard(config);
            })
            .AddScoped<IDateTimeFormatter>(sp =>
            {
                return new DateTimeFormatter_dddd_dd_MMMM_yyyy_HH_mm_DE();
            })
            .AddScoped<IVotationNumerotation>(sp =>
            {
                return new VotationNumerotationParDomaineDInfluence(active: false);
            })
            .AddScoped<ICandidateNameLengthChecker>(sp =>
            {
                return new CandidateNameLengthCheckerStandard(active: true, config.ElectionCandidatNomPrenomLongueurMax);
            })
            .AddScoped<IIndicationDateFinUrneVoteElectroniqueFormater>(sp =>
            {
                return new IndicationDateFinUrneVoteElectroniqueFormaterHeureFuseauHoraire(active: false);
            });
    }

    public static IServiceCollection AddGrisons(this IServiceCollection services, IConfiguration config)
    {
        return services
            .AddScoped<NumerotationCertificat>(sp =>
            {
                return null;
            })
            .AddScoped<IContinuedBackPage>(sp =>
            {
                return new ContinuedBackPageLineChecker(active: true);
            })
            .AddScoped<IImageMerger>(sp =>
            {
                return new ImageMergerStandard(config);
            })
            .AddScoped<IDateTimeFormatter>(sp =>
            {
                return new DateTimeFormatter_dd_MM_yyyy_HH_mm();
            })
            .AddScoped<IVotationNumerotation>(sp =>
            {
                return new VotationNumerotationParDomaineDInfluence(active: false);
            })
            .AddScoped<ICandidateNameLengthChecker>(sp =>
            {
                return new CandidateNameLengthCheckerStandard(active: true, config.ElectionCandidatNomPrenomLongueurMax);
            })
            .AddScoped<IIndicationDateFinUrneVoteElectroniqueFormater>(sp =>
            {
                return new IndicationDateFinUrneVoteElectroniqueFormaterHeureFuseauHoraire(active: true);
            });
    }

    public static IServiceCollection AddPoste(this IServiceCollection services, IConfiguration config)
    {
        return services
            .AddScoped<NumerotationCertificat>(sp =>
            {
                return null;
            })
            .AddScoped<IContinuedBackPage>(sp =>
            {
                return new ContinuedBackPageLineChecker(active: false);
            })
            .AddScoped<IImageMerger>(sp =>
            {
                return new ImageMergerPoste(config);
            })
            .AddScoped<IDateTimeFormatter>(sp =>
            {
                return new DateTimeFormatterBlank();
            })
            .AddScoped<IVotationNumerotation>(sp =>
            {
                return new VotationNumerotationParDomaineDInfluence(active: true);
            })
            .AddScoped<ICandidateNameLengthChecker>(sp =>
            {
                return new CandidateNameLengthCheckerStandard(active: false);
            })
            .AddScoped<IIndicationDateFinUrneVoteElectroniqueFormater>(sp =>
            {
                return new IndicationDateFinUrneVoteElectroniqueFormaterHeureFuseauHoraire(active: false);
            });
    }

    public static IServiceCollection AddThurgovie(this IServiceCollection services, IConfiguration config)
    {
        return services
            .AddScoped<NumerotationCertificat>(sp =>
            {
                return null;
            })
            .AddScoped<IContinuedBackPage>(sp =>
            {
                return new ContinuedBackPageLineChecker(active: false);
            })
            .AddScoped<IImageMerger>(sp =>
            {
                return new ImageMergerStandard(config);
            })
            .AddScoped<IDateTimeFormatter>(sp =>
            {
                return new DateTimeFormatter_dddd_dd_MM_yyyy_HH_mm_MEZ_MESZ_DE();
            })
            .AddScoped<IVotationNumerotation>(sp =>
            {
                return new VotationNumerotationParDomaineDInfluence(active: true);
            })
            .AddScoped<ICandidateNameLengthChecker>(sp =>
            {
                return new CandidateNameLengthCheckerStandard(active: false);
            })
            .AddScoped<IIndicationDateFinUrneVoteElectroniqueFormater>(sp =>
            {
                return new IndicationDateFinUrneVoteElectroniqueFormaterHeureFuseauHoraire(active: false);
            });
    }
}
