// (c) Copyright 2025 Swiss Post Ltd.

using System;

namespace Impression.Engine.Data;

public class WorkItem
{
    public Type CommandType { get; set; }
    public ProducedData Data { get; set; }
}
