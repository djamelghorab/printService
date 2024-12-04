using Impression.Engine.Data;
using System.Threading;

namespace Impression.Engine;

public interface ICommand
{
    void Consume(ProducedData inputData, IProducer producer, CancellationToken cancellationToken);
}
