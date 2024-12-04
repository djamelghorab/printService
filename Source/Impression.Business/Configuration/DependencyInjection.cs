using Impression.Business.Configuration.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Impression.Business.Configuration;

public static class DependencyInjection
{
    public static IServiceCollection AddConfiguration(this IServiceCollection services, IConfiguration config)
    {
        return services
            .AddScoped<IConfiguration>(_ => config)
            .AddScoped<IReportConfig>(sp => sp.GetService<IConfiguration>())
            .AddScoped<IElecteurMergerConfig>(sp => sp.GetService<IConfiguration>())
            .AddScoped<INombreDePageConfig>(sp => sp.GetService<IConfiguration>())
            .AddScoped<IImageMergerConfig>(sp => sp.GetService<IConfiguration>())
            .AddScoped<IReportMergerConfig>(sp => sp.GetService<IConfiguration>())
            .AddScoped<ICoverPageConfig>(sp => sp.GetService<IConfiguration>())
            .AddScoped<ICarteVoteConfig>(sp => sp.GetService<IConfiguration>())
            .AddScoped<ICarteVoteXmlWriterConfig>(sp => sp.GetService<IConfiguration>())
            .AddScoped<IPsPostProcessorConfig>(sp => sp.GetService<IConfiguration>())
            .AddScoped<ISupervisorConfig>(sp => sp.GetService<IConfiguration>())
            .AddScoped<IElecteurTransformerConfig>(sp => sp.GetService<IConfiguration>())
            .AddScoped<IAdresseTransformerConfig>(sp => sp.GetService<IConfiguration>())
            .AddScoped<IAxCryptConfig>(sp => sp.GetService<IConfiguration>())
            .AddScoped<IScrutinMergerConfig>(sp => sp.GetService<IConfiguration>())
            .AddScoped<ISignatureConfig>(sp => sp.GetService<IConfiguration>());
    }
}
