// (c) Copyright 2025 Swiss Post Ltd.

using System.IO;

namespace Impression.Business.Render.ContinuedBack;

public interface IContinuedBackPage
{
    ContinuedBackPageAnalysis Analyse(Stream inputStream);
    bool ShouldRemove(long lineNumber, ContinuedBackPageAnalysis analysis);
}
