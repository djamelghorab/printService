// (c) Copyright 2025 Swiss Post Ltd.

using System;

namespace Impression.Business.Utils.Process;

public class ProcessRunResult
{
    public ProcessRunResultState ProcessRunResultState { get; }
    public Exception Error { get; }
    public int? ExitCode { get; }

    private ProcessRunResult(ProcessRunResultState result, int? exitCode, Exception error)
    {
        ProcessRunResultState = result;
        Error = error;
        ExitCode = exitCode;
    }

    internal static ProcessRunResult Exception(Exception exception)
    {
        return new ProcessRunResult(ProcessRunResultState.Exception, null, exception);
    }

    internal static ProcessRunResult Finished(int exitCode)
    {
        return new ProcessRunResult(ProcessRunResultState.Finished, exitCode, null);
    }
}
