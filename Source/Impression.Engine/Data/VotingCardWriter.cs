// (c) Copyright 2025 Swiss Post Ltd.

using System.Xml;

namespace Impression.Engine.Data;

public class VotingCardWriter
{
    public XmlWriter XmlWriter { get; set; }
    public int Count { get; set; }
    public string File { get; set; }
}
