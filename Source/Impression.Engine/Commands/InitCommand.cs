// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Engine.Commands.Utils;
using Impression.Engine.Data;
using System.Threading;

namespace Impression.Engine.Commands;

/// <summary>
/// Represents the initialization command that triggers a set of startup processes.
/// Implements the ICommand interface.
/// </summary>
public class InitCommand : ICommand
{
    /// <summary>
    /// Entry point for the command execution.
    /// Consumes initial input data and produces a sequence of commands necessary
    /// to initialize the application, such as configuration reading, signature verification, 
    /// monitoring XSL file changes, and preparing the reporting system.
    /// </summary>
    public void Consume(ProducedData inputData, IProducer producer, CancellationToken cancellationToken)
    {
        producer.Produce<ReadInputConfigurationCommand>(null);

        producer.Produce<VerifySignatureEvotingConfigCommand>(null);

        producer.Produce<VerifySignatureEvotingPrintCommand>(null);

        MonitorXslFile(producer);

        WaitToStartReport(producer);
    }

    /// <summary>
    /// Initiates monitoring for any changes in XSL files.
    /// Produces a MonitorXslFileChangesCommand with metadata identifying this command as the source.
    /// </summary>
    private void MonitorXslFile(IProducer producer)
    {
        string sourceId = typeof(InitCommand).ToString();
        var outputData = new ProducedData(sourceId, null);
        producer.Produce<MonitorXslFileChangesCommand>(outputData);
    }

    /// <summary>
    /// Prepares the system to wait until the reporting process can officially start.
    /// Produces a WaitToStartReportCommand with metadata identifying this command as the source.
    /// </summary>
    private void WaitToStartReport(IProducer producer)
    {
        string sourceId = typeof(InitCommand).ToString();
        var outputData = new ProducedData(sourceId, null);
        producer.Produce<WaitToStartReportCommand>(outputData);
    }
}