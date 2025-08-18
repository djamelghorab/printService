// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Configuration.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Impression.Configuration;

public static class DependencyInjection
{
    public static IServiceCollection AddConfiguration(this IServiceCollection services, IConfiguration config)
    {
        return services
            .AddSingleton(_ => config)
            .AddSingleton<IApplicationConfig>(sp => sp.GetService<IConfiguration>())
            .AddSingleton<IDirectoryConfig>(sp => sp.GetService<IConfiguration>())
            .AddSingleton<IReportConfig>(sp => sp.GetService<IConfiguration>())
            .AddSingleton<IElectorMergerConfig>(sp => sp.GetService<IConfiguration>())
            .AddSingleton<IImageMergerConfig>(sp => sp.GetService<IConfiguration>())
            .AddSingleton<IReportMergerConfig>(sp => sp.GetService<IConfiguration>())
            .AddSingleton<IVotingCardConfig>(sp => sp.GetService<IConfiguration>())
            .AddSingleton<IVotingCardXmlWriterConfig>(sp => sp.GetService<IConfiguration>())
            .AddSingleton<IPostScriptProcessorConfig>(sp => sp.GetService<IConfiguration>())
            .AddSingleton<ISupervisorConfig>(sp => sp.GetService<IConfiguration>())
            .AddSingleton<IElectorTransformerConfig>(sp => sp.GetService<IConfiguration>())
            .AddSingleton<IAddressTransformerConfig>(sp => sp.GetService<IConfiguration>())
            .AddSingleton<IEncryptionConfig>(sp => sp.GetService<IConfiguration>())
            .AddSingleton<IContestMergerConfig>(sp => sp.GetService<IConfiguration>())
            .AddSingleton<ISignatureConfig>(sp => sp.GetService<IConfiguration>())
            .AddSingleton<IDynamicDataMatrixConfig>(sp => sp.GetService<IConfiguration>())
            .AddSingleton<ConfigurationEditor>();
    }
}
