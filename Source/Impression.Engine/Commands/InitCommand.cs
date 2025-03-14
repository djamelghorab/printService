// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Engine.Commands.Utils;
using Impression.Engine.Data;
using System.Threading;

namespace Impression.Engine.Commands;

public class InitCommand : ICommand
{
    public void Consume(ProducedData inputData, IProducer producer, CancellationToken cancellationToken)
    {
        producer.Produce<ReadInputConfigurationCommand>(null);

        producer.Produce<VerifySignatureEvotingConfigCommand>(null);

        producer.Produce<VerifySignatureEvotingPrintCommand>(null);

        MonitorXslFile(producer);

        WaitToStartReport(producer);
    }

    private void MonitorXslFile(IProducer producer)
    {
        string sourceId = typeof(InitCommand).ToString();
        var outputData = new ProducedData(sourceId, null);
        producer.Produce<MonitorXslFileChangesCommand>(outputData);
    }

    private void WaitToStartReport(IProducer producer)
    {
        string sourceId = typeof(InitCommand).ToString();
        var outputData = new ProducedData(sourceId, null);
        producer.Produce<WaitToStartReportCommand>(outputData);
    }
}