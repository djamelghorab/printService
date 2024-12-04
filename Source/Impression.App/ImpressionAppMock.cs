using Impression.Enums;
using System;
using System.Globalization;
using System.Threading;

namespace Impression.App;

public class ImpressionAppMock : IImpressionApp
{
    #region Script
    private readonly string script = @"
eCH-0045_Election-Municipality_01.xml : Running
eCH-0045_Election-Municipality_02.xml : Running
eCH-0045_Election-Municipality_03.xml : Running
eCH-0045_Election-Municipality_04.xml : Running
eCH-0045_Election-Municipality_05.xml : Running
eCH-0045_Election-Municipality_06.xml : Running

Running : Running

eCH-0045_Election-Municipality_01.xml : Running
eCH-0045_Election-Municipality_03.xml : Running
eCH-0045_Election-Municipality_06.xml : Running

Running : Running

eCH-0045_Election-Municipality_02.xml : Running
eCH-0045_Election-Municipality_04.xml : Running
eCH-0045_Election-Municipality_05.xml : Running

Running : Running

eCH-0045_Election-Municipality_01.xml : Running
eCH-0045_Election-Municipality_03.xml : Running
eCH-0045_Election-Municipality_06.xml : Running

Running : Running

eCH-0045_Election-Municipality_02.xml : Running
eCH-0045_Election-Municipality_04.xml : Running
eCH-0045_Election-Municipality_05.xml : Running

Running : Running

eCH-0045_Election-Municipality_01.xml : Running
eCH-0045_Election-Municipality_02.xml : Running
eCH-0045_Election-Municipality_03.xml : Running
eCH-0045_Election-Municipality_04.xml : Running
eCH-0045_Election-Municipality_05.xml : Running
eCH-0045_Election-Municipality_06.xml : Running

Running : Running

eCH-0045_Election-Municipality_01.xml : Running
eCH-0045_Election-Municipality_02.xml : Running
eCH-0045_Election-Municipality_03.xml : Running
eCH-0045_Election-Municipality_04.xml : Running
eCH-0045_Election-Municipality_05.xml : Running
eCH-0045_Election-Municipality_06.xml : Running

Running : Running

eCH-0045_Election-Municipality_01.xml : Running
eCH-0045_Election-Municipality_02.xml : Running
eCH-0045_Election-Municipality_03.xml : Running
eCH-0045_Election-Municipality_04.xml : Running
eCH-0045_Election-Municipality_05.xml : Running
eCH-0045_Election-Municipality_06.xml : Running

Running : Running

eCH-0045_Election-Municipality_01.xml : Running
eCH-0045_Election-Municipality_03.xml : Running
eCH-0045_Election-Municipality_06.xml : Running

Running : Running

eCH-0045_Election-Municipality_02.xml : Running
eCH-0045_Election-Municipality_04.xml : Running
eCH-0045_Election-Municipality_05.xml : Running

Running : Running

eCH-0045_Election-Municipality_01.xml : Finished
eCH-0045_Election-Municipality_02.xml : Finished
eCH-0045_Election-Municipality_03.xml : Finished
eCH-0045_Election-Municipality_04.xml : Finished
eCH-0045_Election-Municipality_05.xml : Finished
eCH-0045_Election-Municipality_06.xml : Finished

Running : Finished
";
    #endregion

    private Thread _background;
    private readonly ManualResetEvent _waitevent;
    private CancellationTokenSource _cancellationTokenSource;

    public ImpressionAppMock()
    {
        _waitevent = new ManualResetEvent(true);
    }

    public string PdfDir => "PdfDir";

    public string Title => "ImpressionMock";

    public CultureInfo Language => new("Fr");

    public event Action<string, FileStateEnum> Progress;
    public event Action<ApplicationStateEnum> Running;
    public event Action<int> QueueEvent = delegate { };
    public event Action<ErrorEnum, string, string, string> ErrorEvent = delegate { };
    public event Action<WarningEnum, string, string, string> WarningEvent = delegate { };
    public event Action<bool> IntegrityValidationEvent = delegate { };

    public void Start()
    {
        _cancellationTokenSource = new CancellationTokenSource();
        _background = new Thread(() => Background(_cancellationTokenSource.Token));
        _background.Start();
    }

    public void ListElecteurFiles()
    {
    }

    public void Stop()
    {
        if (_background == null)
        {
            return;
        }

        _cancellationTokenSource.Cancel();

        _background = null;
    }

    private void Background(CancellationToken cancellationToken)
    {
        string[] instructions = script.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string line in instructions)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                break;
            }

            _waitevent.WaitOne();

            string[] file = line.Split(new[] { ':' }, StringSplitOptions.RemoveEmptyEntries);

            string filename = file[0].Trim();
            string value = file[1].Trim();

            if (filename == "Running")
            {
                var applicationState = (ApplicationStateEnum)Enum.Parse(typeof(ApplicationStateEnum), value);
                Running(applicationState);
            }

            if (filename != "Running")
            {
                var fileState = (FileStateEnum)Enum.Parse(typeof(FileStateEnum), value);

                Progress(filename, fileState);
            }

            Thread.Sleep(100);
        }
    }
}
