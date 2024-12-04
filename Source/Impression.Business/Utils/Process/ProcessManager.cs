using Impression.Enums;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;

namespace Impression.Business.Utils.Process;

public class ProcessManager : IDisposable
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
        environmentVariables = environmentVariables ?? new Dictionary<string, string>().ToImmutableDictionary();

        Logger.Debug("exe [{0}]", exe);
        Logger.Debug("argumentTemplate [{0}]", argumentTemplate);
        Logger.Debug("argumentValueList [{0}]", string.Join(' ', argumentValues ?? []));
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

        foreach (KeyValuePair<string, string> entry in environmentVariables)
        {
            process.StartInfo.EnvironmentVariables[entry.Key] = entry.Value;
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
        catch (Exception e)
        {
            Logger.Error(ErrorEnum.ProcessManagerRunException, e);
            Logger.Error(ErrorEnum.ProcessManagerRunException, "FileName [{0}]", exe);
            Logger.Error(ErrorEnum.ProcessManagerRunException, "Arguments [{0}]", string.Join(' ', arguments));

            return ProcessRunResult.Exception(e);
        }
        return ProcessRunResult.Finished(process.ExitCode);
    }
}
