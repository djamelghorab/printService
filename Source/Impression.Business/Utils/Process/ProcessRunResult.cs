using System;

namespace Impression.Business.Utils.Process;

public class ProcessRunResult
{
    public ProcessRunResultEnum ProcessRunResultEnum { get; }
    public Exception Error { get; }
    public int? ExitCode { get; }

    private ProcessRunResult(ProcessRunResultEnum result, int? exitCode, Exception error)
    {
        ProcessRunResultEnum = result;
        Error = error;
        ExitCode = exitCode;
    }

    internal static ProcessRunResult Exception(Exception e)
    {
        return new ProcessRunResult(ProcessRunResultEnum.Exception, null, e);
    }

    internal static ProcessRunResult Finished(int exitCode)
    {
        return new ProcessRunResult(ProcessRunResultEnum.Finished, exitCode, null);
    }
}
