// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.Utils.Process;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text.RegularExpressions;

namespace Impression.Business.Render;

public class FopRenderer
{
    public Regex PageRendered { get; private set; } = new Regex(@"^INFO: Rendered page #([0-9]+)\.$", RegexOptions.Compiled, TimeSpan.FromSeconds(1));
    public Regex GlyphNotAvailable { get; private set; } = new Regex("Glyph \"\\?\" .* not available in font", RegexOptions.Compiled, TimeSpan.FromSeconds(1));

    private readonly string _fopOptsKey = "FOP_OPTS";
    private readonly string _javaHomeKey = "JAVA_HOME";

    private readonly string _fopPath;
    private readonly ProcessManager _processManager;
    private readonly string _fopXconf;
    private readonly string _fopOpts;
    private readonly string _jrePath;

    public FopRenderer(
        ProcessManager processManager,
        string fopPath,
        string fopXconf,
        string fopOpts,
        string jrePath)
    {
        _processManager = processManager;
        _fopPath = fopPath;
        _fopXconf = fopXconf;
        _fopOpts = fopOpts;
        _jrePath = jrePath;
    }

    public ProcessRunResult Render(
        string foFilePath,
        string psFilePath,
        Action<string> stdOut,
        Action<string> stdErr)
    {
        string argumentTemplate = @"-fo {0} -ps {1} -c {2}";
        string[] argumentValues = [foFilePath, psFilePath, _fopXconf];

        var result = _processManager.Run(
            (_, dataReceived) => stdOut(dataReceived.Data),
            (_, dataReceived) => stdErr(dataReceived.Data),
            _fopPath,
            argumentTemplate,
            argumentValues,
            new Dictionary<string, string>
            {
                { _fopOptsKey, _fopOpts },
                { _javaHomeKey, _jrePath },
            }.ToImmutableDictionary());

        return result;
    }
}
