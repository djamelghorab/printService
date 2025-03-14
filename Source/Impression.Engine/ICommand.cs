// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Engine.Data;
using System.Threading;

namespace Impression.Engine;

public interface ICommand
{
    void Consume(ProducedData inputData, IProducer producer, CancellationToken cancellationToken);
}
