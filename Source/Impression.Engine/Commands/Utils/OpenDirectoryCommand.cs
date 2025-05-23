// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Engine.Data;
using Impression.Extensions;
using System;
using System.Threading;

namespace Impression.Engine.Commands.Utils;

/// <summary>
/// Command that optionally opens the output directory in Windows Explorer after processing is completed.
/// </summary>
public class OpenDirectoryCommand : ICommand
{
    private readonly bool _automaticallyOpenDirectory;

    /// <summary>
    /// Initializes a new instance of the OpenDirectoryCommand class.
    /// </summary>
    public OpenDirectoryCommand(bool automaticallyOpenDirectory)
    {
        _automaticallyOpenDirectory = automaticallyOpenDirectory;
    }

    /// <summary>
    /// Opens the output directory in Windows Explorer if the automatic opening is enabled.
    /// </summary>
    public void Consume(ProducedData inputData, IProducer producer, CancellationToken cancellationToken)
    {
        if (!_automaticallyOpenDirectory)
        {
            return;
        }

        var outputFilePathHolder = (OutputFilePathHolder)inputData.Data;
        string outputDirectory = outputFilePathHolder.OutputDirPath;

        if (string.IsNullOrEmpty(outputDirectory))
        {
            return;
        }

        Thread.Sleep(1000);
        var directoryUri = new Uri(outputDirectory);
        directoryUri.OpenInWindowsExplorer();
    }
}
