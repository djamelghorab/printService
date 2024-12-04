namespace Impression.Engine.Data;

public class ImpressionContextWrapper
{
    public ImpressionContextWrapper()
    {
        Instance = new ImpressionContext();
    }

    public ImpressionContext Instance { get; private set; }

    public void ResetInstance()
    {
        Instance = new ImpressionContext();
    }
}
