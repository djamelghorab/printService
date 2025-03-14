// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.Utils.Process;
using System;

namespace Impression.Business.Render;

public class GhostScriptConverter
{
    private readonly string _ghostScriptPath;
    private readonly string _ghostScriptArgs;
    private readonly ProcessManager _processManager;

    public GhostScriptConverter(
        ProcessManager processManager,
        string ghostScriptPath,
        string ghostScriptArgs)
    {
        _processManager = processManager;
        _ghostScriptPath = ghostScriptPath;
        _ghostScriptArgs = ghostScriptArgs;
    }

    public ProcessRunResult Ps2Pdf(
        string psFilePath,
        string pdfFilePath,
        Action<string> stdOut,
        Action<string> stdErr)
    {
        string[] argumentValues = [psFilePath, pdfFilePath];

        return _processManager.Run(
            (_, dataReceived) => stdOut(dataReceived.Data),
            (_, dataReceived) => stdErr(dataReceived.Data),
            _ghostScriptPath,
            _ghostScriptArgs,
            argumentValues
        );
    }
}
