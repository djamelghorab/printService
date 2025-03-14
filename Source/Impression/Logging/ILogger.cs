// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Enums;
using System;

namespace Impression.Logging;

public interface ILogger
{
    void Debug(string message, params object[] args);
    void Info(string message, params object[] args);
    void Warning(Warning warning, string format, params object[] args);
    void Error(Error error);
    void Error(Error error, Exception exception);
    void Error(Error error, string message, params object[] args);
    void ErrorAndException(Error error, string message, params object[] args);
}
