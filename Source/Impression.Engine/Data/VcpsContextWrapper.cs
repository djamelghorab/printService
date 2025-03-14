// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Engine.Data;

public class VcpsContextWrapper
{
    public VcpsContextWrapper()
    {
        Instance = new VcpsContext();
    }

    public VcpsContext Instance { get; private set; }

    public void ResetInstance()
    {
        Instance = new VcpsContext();
    }
}
