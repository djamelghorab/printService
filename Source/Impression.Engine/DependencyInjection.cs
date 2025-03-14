// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.CoverPages;
using Impression.Business.Crypto.Encryption;
using Impression.Business.Crypto.Signature;
using Impression.Business.EvotingConfig;
using Impression.Business.EvotingConfig.Contest;
using Impression.Business.EvotingConfig.Register;
using Impression.Business.EvotingPrint;
using Impression.Business.Image;
using Impression.Business.IndexRecord;
using Impression.Business.Municipalities;
using Impression.Business.Render;
using Impression.Business.Report;
using Impression.Business.Supervisor;
using Impression.Business.Utils;
using Impression.Business.VotingCard;
using Impression.CantonConfiguration;
using Impression.CantonConfiguration.Interfaces;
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
            .AddSingleton<VcpsContextWrapper>()
            .AddTransient<VcpsContext>(serviceProvider =>
            {
                return serviceProvider.GetRequiredService<VcpsContextWrapper>().Instance;
            })
            .AddTransient<VerifySignatureEvotingConfigCommand>(serviceProvider =>
            {
                return new VerifySignatureEvotingConfigCommand(
                    serviceProvider.GetRequiredService<VcpsContext>(),
                    serviceProvider.GetRequiredService<DisFileFinder>(),
                    serviceProvider.GetRequiredService<IStateSupervisor>(),
                    config.SignatureEnabled,
                    serviceProvider.GetRequiredService<SignatureVerifier>(),
                    config.ContestDir);
            })
            .AddTransient<InitCommand>()
            .AddTransient<MonitorXslFileChangesCommand>()
            .AddTransient<WaitToStartReportCommand>()
            .AddTransient<ProcessDataCommand>(serviceProvider =>
            {
                return new ProcessDataCommand(
                    serviceProvider.GetRequiredService<VotersMerger>(),
                    serviceProvider.GetRequiredService<ContestMerger>(),
                    serviceProvider.GetRequiredService<MunicipalityMerger>(),
                    serviceProvider.GetRequiredService<IImageMerger>(),
                    serviceProvider.GetRequiredService<VotingCardConfigMerger>(),
                    serviceProvider.GetRequiredService<ContestValidator>(),
                    serviceProvider.GetRequiredService<CodeMerger>(),
                    config.IndexRecordUsed,
                    serviceProvider.GetRequiredService<IndexRecordMerger>(),
                    serviceProvider.GetRequiredService<VotingCardXmlWriter>(),
                    serviceProvider.GetRequiredService<XmlWriterSettings>(),
                    config.CardXmlTempDir,
                    serviceProvider.GetRequiredService<IStateSupervisor>(),
                    serviceProvider.GetRequiredService<VcpsContext>(),
                    serviceProvider.GetRequiredService<CoverPageBusiness>());
            })
            .AddTransient<VerifySignatureEvotingPrintCommand>(serviceProvider =>
            {
                return new VerifySignatureEvotingPrintCommand(
                    config.SignatureEnabled,
                    serviceProvider.GetRequiredService<SignatureVerifier>(),
                    serviceProvider.GetRequiredService<DisFileFinder>(),
                    config.ContestDir);
            })
            .AddTransient<ReadInputEvotingPrintCommand>()
            .AddTransient<ReadInputEvotingConfigCommand>()
            .AddTransient<ReadInputVotersCommand>(serviceProvider =>
            {
                return new ReadInputVotersCommand(
                    serviceProvider.GetRequiredService<EvotingConfigReader<Generated.EvotingConfig.V60.configuration>>(),
                    serviceProvider.GetRequiredService<VotersTransformer>(),
                    serviceProvider.GetRequiredService<VcpsContext>(),
                    serviceProvider.GetRequiredService<IStateSupervisor>());
            })
            .AddTransient<ReadInputConfigurationCommand>(serviceProvider =>
            {
                return new ReadInputConfigurationCommand(
                    serviceProvider.GetRequiredService<MunicipalityFileReader>(),
                    config.MunicipalitiesXml,
                    serviceProvider.GetRequiredService<VcpsContext>(),
                    config.IndexRecordUsed,
                    serviceProvider.GetRequiredService<IndexRecordFileReader>(),
                    config.IndexRecordXml,
                    serviceProvider.GetRequiredService<VotingCardConfigReader>(),
                    serviceProvider.GetRequiredService<IVotingCardConfig>());
            })
            .AddTransient<SynchroniseContextCommand>()
            .AddTransient<GenerateVotingCardCommand>(serviceProvider =>
            {
                return new GenerateVotingCardCommand(
                    serviceProvider.GetRequiredService<XslTransformer>(),
                    config.XslXmlTempDir,
                    config.XslXml,
                    config.XslFoTempDir,
                    config.XslFo,
                    config.XslXmlEncoding,
                    config.GsGeneratePdf,
                    config.Debug,
                    config.FopPdfReader,
                    serviceProvider.GetRequiredService<FopRenderer>(),
                    config.PrePsTempDir,
                    serviceProvider.GetRequiredService<PostScriptProcessor>(),
                    config.PsOutputDir,
                    serviceProvider.GetRequiredService<IStateSupervisor>(),
                    serviceProvider.GetRequiredService<GhostScriptConverter>(),
                    config.PdfOutputDir);
            })
            .AddTransient<PackageOutputFilesCommand>(serviceProvider =>
            {
                return new PackageOutputFilesCommand(
                    config.SignatureEnabled,
                    serviceProvider.GetRequiredService<Signer>(),
                    serviceProvider.GetRequiredService<IStateSupervisor>(),
                    serviceProvider.GetRequiredService<FileZipper>(),
                    config.ZipTempDir,
                    serviceProvider.GetRequiredService<VcpsContext>(),
                    config.EncryptionPsExecution,
                    config.EncryptionPdfExecution,
                    serviceProvider.GetRequiredService<FileEncryptor>(),
                    config.EncryptedOutputDir);
            })
            .AddTransient<GenerateReportCommand>(serviceProvider =>
            {
                return new GenerateReportCommand(
                    serviceProvider.GetRequiredService<ReportMerger>(),
                    serviceProvider.GetRequiredService<VcpsContext>(),
                    serviceProvider.GetRequiredService<ReportWriter>(),
                    serviceProvider.GetRequiredService<IReportConfig>(),
                    serviceProvider.GetRequiredService<XslTransformer>(),
                    serviceProvider.GetRequiredService<FopRenderer>(),
                    config.OutputDir,
                    serviceProvider.GetRequiredService<GhostScriptConverter>(),
                    config.SignatureEnabled,
                    serviceProvider.GetRequiredService<Signer>(),
                    serviceProvider.GetRequiredService<FileZipper>(),
                    config.ZipTempDir,
                    config.EncryptionPsExecution,
                    config.EncryptionPdfExecution,
                    serviceProvider.GetRequiredService<FileEncryptor>(),
                    config.EncryptedOutputDir,
                    serviceProvider.GetRequiredService<IStateSupervisor>());
            })
            .AddTransient<OpenDirectoryCommand>(_ =>
            {
                return new OpenDirectoryCommand(config.OpenDirectory);
            });
    }
}
