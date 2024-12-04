namespace Impression.Engine.Data;

public class ProduceData
{
    public ProduceData(string sourceid, object data)
    {
        SourceId = sourceid;
        Data = data;
    }
    public string SourceId { get; private set; }
    public object Data { get; private set; }
}
