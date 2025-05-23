// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business;
using Impression.Configuration;
using Impression.Engine;
using Impression.Logging;
using log4net.Config;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.IO;

namespace Impression.App;

public static class DependencyInjection
{
    private static readonly string ConfigFileName = "VotingCardPrintService.config";
    private static readonly string CrashLogFilePath = @".\Log\VCPS.Crash.log";

    public static IHost CreateHost()
    {
        try
        {
            var configuration = GetConfiguration();
            ConfigureLog4Net(configuration);

            return Host.CreateDefaultBuilder()
                .ConfigureServices((_, services) =>
                {
                    services.AddApp(configuration);
                })
                .Build();
        }
        catch (Exception exception)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(CrashLogFilePath));
            File.WriteAllText(CrashLogFilePath, exception.ToString());
            throw;
        }
    }

    private static void ConfigureLog4Net(DefaultConfiguration config)
    {
        if (!File.Exists(config.Log4NetConfig))
        {
            throw new InvalidProgramException($"Invalid logger configuration [VCPS.Application.Log4NetConfig: {config.Log4NetConfig}]");
        }

        var configurationFile = new System.IO.FileInfo(config.Log4NetConfig);
        XmlConfigurator.Configure(configurationFile);
        Logger.GetInstance(typeof(DependencyInjection)).Info($"Logger initialized with config file: {configurationFile.FullName}");
    }

    private static void AddApp(this IServiceCollection services, Configuration.IConfiguration config)
    {
        services
            .AddConfiguration(config)
            .AddBusiness(config)
            .AddEngine(config)
            .AddSingleton<VcpsAttacherEvent, VcpsAttacherEvent>()
            .AddSingleton<IVcpsApp, VcpsApp>();
    }

    private static DefaultConfiguration GetConfiguration()
    {
        string exeDirectory = Path.GetDirectoryName(AppContext.BaseDirectory);
        string configurationFilePath = Path.Combine(exeDirectory, ConfigFileName);
        var configurationOverride = ConfigurationUtil.GetDictionaryFromConfigurationFile(configurationFilePath);

        var configurationUtil = new ConfigurationUtil(configurationOverride);
        return new DefaultConfiguration(configurationUtil);
    }
}
