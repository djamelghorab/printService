using System.Xml;

namespace Impression.Engine.Data;

public class CarteWriter
{
    public XmlWriter XmlWriter { get; set; }
    public int Count { get; set; }
    public string File { get; set; }
}
