using Impression.Engine.Data;
using System;
using System.Threading;

namespace Impression.Engine.Commands;

public class InitGravityCommand : ICommand
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(InitGravityCommand));

    public void Consume(ProduceData data, Action<ItemTypeEnum, ProduceData> produce, CancellationToken cancellationToken)
    {
        produce(ItemTypeEnum.ProcessInputConfiguration, null);

        produce(ItemTypeEnum.ConfigurationGravityDir, null);

        produce(ItemTypeEnum.EvotingPrintSigned, null);

        FileWatcher(produce);

        SupervisorNotifier(produce);
    }

    private void FileWatcher(Action<ItemTypeEnum, ProduceData> produce)
    {
        string sourceid = typeof(InitGravityCommand).ToString();
        var producedata = new ProduceData(sourceid, null);
        produce(ItemTypeEnum.FileWatcher, producedata);
    }

    private void SupervisorNotifier(Action<ItemTypeEnum, ProduceData> produce)
    {
        string sourceid = typeof(InitGravityCommand).ToString();
        var producedata = new ProduceData(sourceid, null);
        produce(ItemTypeEnum.Notify, producedata);
    }
}