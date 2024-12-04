using Impression.Business.Utils.Process;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text.RegularExpressions;

namespace Impression.Business.Render;

public class FopRenderer
{
    public Regex PageRendered { get; private set; } = new Regex(@"^INFO: Rendered page #([0-9]+)\.$", RegexOptions.Compiled);
    public Regex GlyphNotAvailable { get; private set; } = new Regex("Glyph \"\\?\" .* not available in font", RegexOptions.Compiled);

    private readonly string _fopOptsKey = "FOP_OPTS";
    private readonly string _javaHomeKey = "JAVA_HOME";

    private readonly string _fopPath;
    private readonly ProcessManager _process;
    private readonly string _fopXconf;
    private readonly string _fopOpts;
    private readonly string _jrePath;

    public FopRenderer(ProcessManager process, string fopPath, string fopXconf, string fopOpts, string jrePath)
    {
        _process = process;
        _fopPath = fopPath;
        _fopXconf = fopXconf;
        _fopOpts = fopOpts;
        _jrePath = jrePath;
    }

    public ProcessRunResult Render(string fo, string output, Action<string> stdout, Action<string> stderr)
    {
        string argumentTemplate = @"-fo {0} -ps {1} -c {2}";
        string[] argumentValues = [fo, output, _fopXconf];

        var result = _process.Run(
            (_, o) => stdout(o.Data),
            (_, o) => stderr(o.Data),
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
