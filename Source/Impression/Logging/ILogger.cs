using Impression.Enums;
using System;

namespace Impression.Logging;

public interface ILogger
{
    void Debug(string message, params object[] args);
    void Info(string message, params object[] args);
    void Warning(WarningEnum warning, string format, params object[] args);
    void Error(ErrorEnum error);
    void Error(ErrorEnum error, Exception exception);
    void Error(ErrorEnum error, string message, params object[] args);
    void ErrorAndException(ErrorEnum error, string message, params object[] args);
}
