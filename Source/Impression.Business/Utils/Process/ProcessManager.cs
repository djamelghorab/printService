// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Enums;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;

namespace Impression.Business.Utils.Process;

public sealed class ProcessManager : IDisposable
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ProcessManager));

    private readonly ConcurrentDictionary<System.Diagnostics.Process, object> _runningprocess = new();
    public void Dispose()
    {
        foreach (var process in _runningprocess.Keys)
        {
            try
            {
                process.CloseMainWindow();
                process.Close();
                process.Dispose();
            }
            catch
            {
                // do nothing
            }
        }
    }

    public ProcessRunResult Run(
        DataReceivedEventHandler output,
        DataReceivedEventHandler error,
        string exe,
        string argumentTemplate,
        string[] argumentValues = null,
        IImmutableDictionary<string, string> environmentVariables = null)
    {
        environmentVariables ??= new Dictionary<string, string>().ToImmutableDictionary();

        Logger.Debug("exe [{0}]", exe);
        Logger.Debug("argumentTemplate [{0}]", argumentTemplate);
        Logger.Debug(
            "environmentVariables [{0}]",
            String.Join(" | ", environmentVariables.Select(x => $"{x.Key} => {x.Value}")));

        using var process = new System.Diagnostics.Process();
        process.StartInfo.FileName = exe;
        process.StartInfo.CreateNoWindow = true;
        process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
        process.StartInfo.UseShellExecute = false;
        process.StartInfo.RedirectStandardError = true;
        process.StartInfo.RedirectStandardOutput = true;

        string[] arguments = ArgumentListConverter.ToArgumentList(argumentTemplate, argumentValues);

        foreach (string argument in arguments)
        {
            process.StartInfo.ArgumentList.Add(argument);
        }

        process.OutputDataReceived += output;
        process.ErrorDataReceived += error;

        foreach (var environmentVariable in environmentVariables)
        {
            process.StartInfo.EnvironmentVariables[environmentVariable.Key] = environmentVariable.Value;
        }

        try
        {
            _runningprocess.TryAdd(process, null);

            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            process.WaitForExit();

            _runningprocess.TryRemove(process, out object _);
        }
        catch (Exception exception)
        {
            Logger.Error(Error.ProcessManagerRunException, exception);
            Logger.Error(Error.ProcessManagerRunException, "FileName [{0}]", exe);
            Logger.Error(Error.ProcessManagerRunException, "Arguments [{0}]", string.Join(' ', arguments));

            return ProcessRunResult.Exception(exception);
        }
        return ProcessRunResult.Finished(process.ExitCode);
    }
}
