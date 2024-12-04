using Impression.Engine.Data;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace Impression.Engine.Commands.Utils;

public class DirectoryOpenerCommand : ICommand
{
    private readonly bool _open;

    public DirectoryOpenerCommand(bool open)
    {
        _open = open;
    }
    public void Consume(ProduceData data, Action<ItemTypeEnum, ProduceData> produce, CancellationToken cancellationToken)
    {
        if (!_open)
        {
            return;
        }

        var outputFilePathHolder = (OutputFilePathHolder)data.Data;
        string directory = outputFilePathHolder.OutputDirPath;

        if (string.IsNullOrEmpty(directory))
        {
            return;
        }

        Thread.Sleep(1000);
        var directoryInfo = new DirectoryInfo(directory);

        if (directoryInfo.Exists)
        {
            Process.Start("C:\\Windows\\explorer.exe", directoryInfo.FullName);
        }
    }
}
