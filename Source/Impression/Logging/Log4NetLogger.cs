// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Contract;
using Impression.Enums;
using log4net;
using System;

namespace Impression.Logging;

public class Log4NetLogger : ILogger
{
    private readonly ILog _log;

    public delegate void NotifyErrorEvent(Error error, string detail);
    public static event NotifyErrorEvent NotifyError = delegate { };

    public delegate void NotifyWarningEvent(Warning warning, string detail);
    public static event NotifyWarningEvent NotifyWarning = delegate { };

    internal Log4NetLogger(Type type)
    {
        _log = LogManager.GetLogger(type.Name);
    }

    public void Debug(string message, params object[] args)
    {
        _log.DebugFormat(message, args);
    }

    public void Info(string message, params object[] args)
    {
        _log.InfoFormat(message, args);
    }

    public void Warning(Warning warning, string format, params object[] args)
    {
        string formatted = string.Format(format, args);
        string fullMessage = string.Format("{1}. {0} - {2}", (int)warning, warning, formatted);
        _log.WarnFormat(fullMessage);

        RaiseNotifyWarning(warning, fullMessage);
    }

    public void Error(Error error)
    {
        string message = string.Format("{1}. {0}", (int)error, error);
        _log.Error(message);

        RaiseNotifyError(error, message);
    }

    public void Error(Error error, Exception exception)
    {
        string message = string.Format("{1}. {0}", (int)error, error);
        _log.Error(message, exception);

        RaiseNotifyError(error, message);
    }

    public void Error(Error error, string message, params object[] args)
    {
        string formatted = string.Format(message, args);
        string fullmessage = string.Format("{1}. {0} - {2}", (int)error, error, formatted);
        _log.Error(fullmessage);

        RaiseNotifyError(error, fullmessage);
    }

    public void ErrorAndException(Error error, string message, params object[] args)
    {
        Error(error, message, args);

        Ensure.Fail(error);
    }

    private static void RaiseNotifyWarning(Warning warning, string detail)
    {
        NotifyWarning?.Invoke(warning, detail);
    }

    private static void RaiseNotifyError(Error error, string detail)
    {
        NotifyError?.Invoke(error, detail);
    }
}
