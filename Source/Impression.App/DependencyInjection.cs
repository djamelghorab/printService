using Impression.Business.Configuration;
using Impression.Engine;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Impression.App;

public static class DependencyInjection
{
    public static IHost App
    {
        get
        {
            var host = Host.CreateDefaultBuilder()
                .ConfigureServices((_, services) =>
                {

                    var settings = System.Configuration.ConfigurationManager.AppSettings;
                    var configUtil = new ConfigurationUtil(settings);
                    var cantonConfiguration = configUtil.GetCantonConfiguration();

                    services
                        .AddApp(cantonConfiguration)
                    ;

                })
                .Build();

            return host;
        }
    }
    private static void AddApp(this IServiceCollection services, IConfiguration config)
    {
        services
            .AddEngine(config)
            .AddScoped<ImpressionAttacherEvent, ImpressionAttacherEvent>()
            .AddScoped<IImpressionApp, ImpressionApp>()
            .AddScoped<IEngine, Engine>();
    }
}
