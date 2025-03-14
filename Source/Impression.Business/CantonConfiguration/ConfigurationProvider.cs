// (c) Copyright 2025 Swiss Post Ltd.

using Impression.CantonConfiguration;
using Impression.Enums;
using Impression.Generated.CantonConfiguration;
using System;
using System.Collections.Concurrent;

namespace Impression.Business.CantonConfiguration;

public class ConfigurationProvider
{
    private readonly ConfigurationUtil _configurationUtil;

    public ConfigurationProvider(ConfigurationUtil configurationUtil)
    {
        _configurationUtil = configurationUtil;
    }

    public IConfiguration GetCantonConfiguration()
    {
        bool success = _configurationUtil.TryEnumOrDefault("VCPS.Application.Canton", Canton.SwissPost, out var canton);

        if (!success)
        {
            string sCanton = _configurationUtil.StringOrDefault("VCPS.Application.Canton", "CantonUnspecified");
            throw new InvalidProgramException($"Invalid canton configuration [VCPS.Application.Canton: {sCanton}]");
        }

        var configByCanton = new ConcurrentDictionary<Enums.Canton, Func<ConfigurationUtil, IConfiguration>>();
        configByCanton.TryAdd(Canton.BS, util => new ConfigurationBS(util));
        configByCanton.TryAdd(Canton.SwissPost, util => new ConfigurationSwissPost(util));
        configByCanton.TryAdd(Canton.GR, util => new ConfigurationGR(util));
        configByCanton.TryAdd(Canton.TG, util => new ConfigurationTG(util));

        success = configByCanton.TryGetValue(canton, out var config);

        if (!success)
        {
            throw new InvalidProgramException($"Canton configuration not configured [CantonEnum: {canton}]");
        }

        return config(_configurationUtil);

    }
}
