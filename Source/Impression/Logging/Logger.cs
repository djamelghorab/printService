// (c) Copyright 2025 Swiss Post Ltd.

using System;
using System.Collections.Concurrent;

namespace Impression.Logging;

public static class Logger
{
    private static readonly ConcurrentDictionary<Type, ILogger> Instances = new();

    public static ILogger GetInstance(Type type)
    {
        return Instances.GetOrAdd(type, new Log4NetLogger(type));
    }
}
