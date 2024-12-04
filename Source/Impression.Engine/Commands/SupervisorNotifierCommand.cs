using Impression.Business.Supervisor;
using Impression.Engine.Data;
using System;
using System.Threading;

namespace Impression.Engine.Commands;

public class SupervisorNotifierCommand : ICommand
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(SupervisorNotifierCommand));

    private readonly ISupervisor _supervisor;

    public SupervisorNotifierCommand(ISupervisor supervisor)
    {
        _supervisor = supervisor;
    }

    public void Consume(ProduceData data, Action<ItemTypeEnum, ProduceData> produce, CancellationToken cancellationToken)
    {
        Logger.Info("Supervisor Notifier");

        _supervisor.Start(_supervisor.ReportIdentifier);

        _supervisor.AllElecteurDatFileFinished += delegate ()
        {
            string sourceid = typeof(SupervisorNotifierCommand).ToString();
            var producedata = new ProduceData(sourceid, null);
            produce(ItemTypeEnum.AllInputVoterProcessed, producedata);
        };
    }
}
