using Impression.Engine.Data;
using System;
using System.Threading;

namespace Impression.Engine;

public interface ICommand
{
    void Consume(ProduceData data, Action<ItemTypeEnum, ProduceData> produce, CancellationToken cancellationToken);
}
