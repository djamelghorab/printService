using Impression.Contract;
using Impression.Enums;
using log4net;
using System;

namespace Impression.Logging;

public class Log4NetLogger : ILogger
{
    private readonly ILog _log;

    public delegate void NotifyErrorEvent(ErrorEnum errorEnum, string detail);
    private static event NotifyErrorEvent _notifyError = delegate { };
    public static event NotifyErrorEvent NotifyError
    {
        add => _notifyError += value;
        remove => _notifyError -= value;
    }

    public delegate void NotifyWarningEvent(WarningEnum warningEnum, string detail);
    private static event NotifyWarningEvent _notifyWarning = delegate { };
    public static event NotifyWarningEvent NotifyWarning
    {
        add => _notifyWarning += value;
        remove => _notifyWarning -= value;
    }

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

    public void Warning(WarningEnum warning, string format, params object[] args)
    {
        string formatted = string.Format(format, args);
        string fullMessage = string.Format("{1}. {0} - {2}", (int)warning, warning, formatted);
        _log.WarnFormat(fullMessage);

        RaiseNotifyWarning(warning, fullMessage);
    }

    public void Error(ErrorEnum error)
    {
        string message = string.Format("{1}. {0}", (int)error, error);
        _log.Error(message);

        RaiseNotifyError(error, message);
    }

    public void Error(ErrorEnum error, Exception exception)
    {
        string message = string.Format("{1}. {0}", (int)error, error);
        _log.Error(message, exception);

        RaiseNotifyError(error, message);
    }

    public void Error(ErrorEnum error, string message, params object[] args)
    {
        string formatted = string.Format(message, args);
        string fullmessage = string.Format("{1}. {0} - {2}", (int)error, error, formatted);
        _log.Error(fullmessage);

        RaiseNotifyError(error, fullmessage);
    }

    public void ErrorAndException(ErrorEnum error, string message, params object[] args)
    {
        Error(error, message, args);

        Ensure.Fail(error);
    }

    private void RaiseNotifyWarning(WarningEnum warningEnum, string detail)
    {
        _notifyWarning?.Invoke(warningEnum, detail);
    }

    private void RaiseNotifyError(ErrorEnum errorEnum, string detail)
    {
        _notifyError?.Invoke(errorEnum, detail);
    }
}
