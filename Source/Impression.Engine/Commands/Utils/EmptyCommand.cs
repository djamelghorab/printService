using Impression.Engine.Data;
using System;
using System.Threading;

namespace Impression.Engine.Commands.Utils;

public class EmptyCommand : ICommand
{
    public void Consume(ProduceData data, Action<ItemTypeEnum, ProduceData> produce, CancellationToken cancellationToken)
    {
        // Method intentionally left empty.
    }
}
