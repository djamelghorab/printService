using Impression.Business.Utils.Process;
using System;

namespace Impression.Business.Render;

public class GsConverter
{
    private readonly string _gspath;
    private readonly string _gsargs;
    private readonly ProcessManager _process;

    public GsConverter(ProcessManager process, string gspath, string gsargs)
    {
        _process = process;
        _gspath = gspath;
        _gsargs = gsargs;
    }

    public ProcessRunResult Ps2Pdf(string ps, string pdf, Action<string> stdout, Action<string> stderr)
    {
        string[] argumentValues = [ps, pdf];

        return _process.Run(
            (_, o) => stdout(o.Data),
            (_, o) => stderr(o.Data),
            _gspath,
            _gsargs,
            argumentValues
        );
    }
}
