// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.Supervisor;
using Impression.Engine.Data;
using System.Threading;

namespace Impression.Engine.Commands.Utils;

public class WaitToStartReportCommand : ICommand
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(WaitToStartReportCommand));

    private readonly IStateSupervisor _stateSupervisor;

    public WaitToStartReportCommand(IStateSupervisor stateSupervisor)
    {
        _stateSupervisor = stateSupervisor;
    }

    public void Consume(ProducedData inputData, IProducer producer, CancellationToken cancellationToken)
    {
        Logger.Info("Supervisor Notifier");

        _stateSupervisor.Start(_stateSupervisor.ReportIdentifier);

        _stateSupervisor.OnAllFinished += delegate ()
        {
            string sourceId = typeof(WaitToStartReportCommand).ToString();
            var outputData = new ProducedData(sourceId, null);
            producer.Produce<GenerateReportCommand>(outputData);
        };
    }
}
