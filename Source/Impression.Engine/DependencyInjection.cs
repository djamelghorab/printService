using Impression.Business;
using Impression.Business.Communes;
using Impression.Business.Configuration;
using Impression.Business.Configuration.Interfaces;
using Impression.Business.Crypto.Encryption;
using Impression.Business.Crypto.Signature;
using Impression.Business.EvotingConfig;
using Impression.Business.EvotingConfig.Contest;
using Impression.Business.EvotingConfig.Register;
using Impression.Business.EvotingPrint;
using Impression.Business.Image;
using Impression.Business.IndexRecord;
using Impression.Business.Render;
using Impression.Business.Report;
using Impression.Business.Supervisor;
using Impression.Business.Utils;
using Impression.Business.VotingCard;
using Impression.Engine.Commands;
using Impression.Engine.Commands.Utils;
using Impression.Engine.Data;
using Microsoft.Extensions.DependencyInjection;
using System.Xml;

namespace Impression.Engine;

public static class DependencyInjection
{
    public static IServiceCollection AddEngine(this IServiceCollection services, IConfiguration config)
    {
        return services
            .AddBusiness(config)
            .AddSingleton<ImpressionContextWrapper>()
            .AddTransient<ImpressionContext>(sp =>
            {
                return sp.GetRequiredService<ImpressionContextWrapper>().Instance;
            })
            .AddTransient<VerifySignatureEvotingConfigCommand<Generated.EvotingConfig.V60.configuration>>(sp =>
            {
                return new VerifySignatureEvotingConfigCommand<Generated.EvotingConfig.V60.configuration>(
                    sp.GetRequiredService<ImpressionContext>(),
                    sp.GetRequiredService<DisFileFinder>(),
                    sp.GetRequiredService<ISupervisor>(),
                    config.SignatureEnabled,
                    sp.GetRequiredService<SignatureVerifier>(),
                    config.ScrutinDir);
            })
            .AddTransient<InitGravityCommand>()
            .AddTransient<EmptyCommand>()
            .AddTransient<XslfoWatcherCommand>(_ =>
            {
                return new XslfoWatcherCommand(
                        config.EngineWatchDir,
                        config.ScrutinDir);
            })
            .AddTransient<SupervisorNotifierCommand>()
            .AddTransient<TransformDataCommand>(sp =>
            {
                return new TransformDataCommand(
                    sp.GetRequiredService<VotersMerger>(),
                    sp.GetRequiredService<ContestMerger>(),
                    sp.GetRequiredService<CommuneMerger>(),
                    sp.GetRequiredService<IImageMerger>(),
                    sp.GetRequiredService<CarteVoteConfigMerger>(),
                    sp.GetRequiredService<ContestValidator>(),
                    sp.GetRequiredService<CodeMerger>(),
                    config.IndexRecordUsed,
                    sp.GetRequiredService<IndexRecordMerger>(),
                    sp.GetRequiredService<CarteVoteXmlWriter>(),
                    sp.GetRequiredService<XmlWriterSettings>(),
                    config.CarteXmlTempDir,
                    sp.GetRequiredService<ISupervisor>(),
                    sp.GetRequiredService<ImpressionContext>());
            })
            .AddTransient<VerifySignatureEvotingPrintCommand>(sp =>
            {
                return new VerifySignatureEvotingPrintCommand(
                    config.SignatureEnabled,
                    sp.GetRequiredService<SignatureVerifier>(),
                    sp.GetRequiredService<DisFileFinder>(),
                    config.ScrutinDir);
            })
            .AddTransient<ProcessInputEvotingPrintCommand>()
            .AddTransient<ProcessInputContestCommand<Generated.EvotingConfig.V60.configuration>>()
            .AddTransient<ProcessInputVoterCommand<Generated.EvotingConfig.V60.configuration>>(sp =>
            {
                return new ProcessInputVoterCommand<Generated.EvotingConfig.V60.configuration>(
                    sp.GetRequiredService<EvotingConfigReader<Generated.EvotingConfig.V60.configuration>>(),
                    sp.GetRequiredService<VotersTransformer>(),
                    sp.GetRequiredService<ImpressionContext>(),
                    sp.GetRequiredService<ISupervisor>());
            })
            .AddTransient<ProcessInputConfigurationCommand>(sp =>
            {
                return new ProcessInputConfigurationCommand(
                    sp.GetRequiredService<CommunesFileReader>(),
                    config.CommunesXml,
                    sp.GetRequiredService<ImpressionContext>(),
                    config.IndexRecordUsed,
                    sp.GetRequiredService<IndexRecordFileReader>(),
                    config.IndexRecordXml,
                    sp.GetRequiredService<CarteVoteConfigReader>(),
                    sp.GetRequiredService<ICarteVoteConfig>());
            })
            .AddTransient<EnsureProcessedInputDataCommand>()
            .AddTransient<ProcessLayoutCommand>(sp =>
            {
                return new ProcessLayoutCommand(
                    sp.GetRequiredService<XslTransformer>(),
                    config.XslXmlTempDir,
                    config.XslXml,
                    config.XslFoTempDir,
                    config.XslFo,
                    config.CantonPassword,
                    config.XslXmlEncoding,
                    config.GsGeneratePdf,
                    config.Debug,
                    config.FopPdfReader,
                    sp.GetRequiredService<FopRenderer>(),
                    config.PrePsTempDir,
                    sp.GetRequiredService<PsPostProcessor>(),
                    config.PsOutputDir,
                    sp.GetRequiredService<ISupervisor>(),
                    sp.GetRequiredService<GsConverter>(),
                    config.PdfOutputDir);
            })
            .AddTransient<ProcessOutputFilesCommand>(sp =>
            {
                return new ProcessOutputFilesCommand(
                    config.SignatureEnabled,
                    sp.GetRequiredService<Signer>(),
                    sp.GetRequiredService<ISupervisor>(),
                    sp.GetRequiredService<FileZipper>(),
                    config.ZipTempDir,
                    sp.GetRequiredService<ImpressionContext>(),
                    config.EncryptionPsExecution,
                    config.EncryptionPdfExecution,
                    sp.GetRequiredService<AxCrypt>(),
                    config.AxxOutputDir);
            })
            .AddTransient<ProcessReportCommand>(sp =>
            {
                return new ProcessReportCommand(
                    sp.GetRequiredService<ReportMerger>(),
                    sp.GetRequiredService<ImpressionContext>(),
                    sp.GetRequiredService<ReportWriter>(),
                    sp.GetRequiredService<IReportConfig>(),
                    sp.GetRequiredService<XslTransformer>(),
                    config.CantonPassword,
                    sp.GetRequiredService<FopRenderer>(),
                    config.OutputDir,
                    sp.GetRequiredService<GsConverter>(),
                    config.SignatureEnabled,
                    sp.GetRequiredService<Signer>(),
                    sp.GetRequiredService<FileZipper>(),
                    config.ZipTempDir,
                    config.EncryptionPsExecution,
                    config.EncryptionPdfExecution,
                    sp.GetRequiredService<AxCrypt>(),
                    config.AxxOutputDir,
                    sp.GetRequiredService<ISupervisor>());
            })
            .AddTransient<DirectoryOpenerCommand>(_ =>
            {
                return new DirectoryOpenerCommand(config.OpenDirectory);
            });
    }
}
