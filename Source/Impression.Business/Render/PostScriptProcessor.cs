// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.Render.ContinuedBack;
using Impression.Business.Render.PageNumbering;
using System.IO;

namespace Impression.Business.Render;

public class PostScriptProcessor
{
    private readonly IContinuedBackPage _continuedBackPage;
    private readonly IPageNumberingProcessor _pageNumberingProcessor;

    public PostScriptProcessor(
        IContinuedBackPage continuedBackPage,
        IPageNumberingProcessor pageNumberingProcessor
        )
    {
        _continuedBackPage = continuedBackPage;
        _pageNumberingProcessor = pageNumberingProcessor;
    }

    public bool PostProcess(Stream inputStream, Stream outputStream)
    {
        var pageNumberingAnalysis = _pageNumberingProcessor.Analyse(inputStream);
        var continuedBackPageAnalysis = _continuedBackPage.Analyse(inputStream);
        return Process(inputStream, outputStream, continuedBackPageAnalysis, pageNumberingAnalysis);
    }

    private bool Process(
        Stream inputStream,
        Stream outputStream,
        ContinuedBackPageAnalysis continuedBackPageAnalysis,
        PageNumberingAnalysis pageNumberingAnalysis)
    {
        long readLineCounted = 0;
        int currentPageNumber = _pageNumberingProcessor.InitialPageNumber;
        int currentVotingCard = _pageNumberingProcessor.InitialVotingCardIndex;

        using var reader = new StreamReader(inputStream);
        using var writer = new StreamWriter(outputStream);

        while (true)
        {
            string line = reader.ReadLine();
            readLineCounted++;

            if (line == null)
            {
                break;
            }

            // Warning: no line must have been removed or added to the stream before this method
            if (_continuedBackPage.ShouldRemove(readLineCounted, continuedBackPageAnalysis))
            {
                continue;
            }

            line = _pageNumberingProcessor.ProcessNumbering(line, ref currentPageNumber, ref currentVotingCard, pageNumberingAnalysis);

            writer.Write(line + "\n");
        }

        return true;
    }
}
