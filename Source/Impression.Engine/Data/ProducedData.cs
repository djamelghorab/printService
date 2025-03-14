// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Engine.Data;

public class ProducedData
{
    public ProducedData(string sourceId, object data)
    {
        SourceId = sourceId;
        Data = data;
    }
    public string SourceId { get; private set; }
    public object Data { get; private set; }
}
