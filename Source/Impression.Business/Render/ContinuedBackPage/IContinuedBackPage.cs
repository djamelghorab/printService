using System.IO;

namespace Impression.Business.Render.ContinuedBackPage;

public interface IContinuedBackPage
{
    ContinuedBackPageAnalyse Analyse(Stream instream);
    bool ShouldRemove(long lineNumber, ContinuedBackPageAnalyse analyse);
}
