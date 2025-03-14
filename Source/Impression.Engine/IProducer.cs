// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Engine.Data;

namespace Impression.Engine
{
    public interface IProducer
    {
        void Produce<TCommand>(string sourceId, object data) where TCommand : ICommand;
        void Produce<TCommand>(ProducedData data) where TCommand : ICommand;
    }
}
