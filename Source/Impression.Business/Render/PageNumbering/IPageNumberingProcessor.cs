// (c) Copyright 2025 Swiss Post Ltd.

using System.IO;

namespace Impression.Business.Render.PageNumbering;

public interface IPageNumberingProcessor
{
    int InitialPageNumber { get; }
    int InitialVotingCardIndex { get; }
    PageNumberingAnalysis Analyse(Stream inputStream);
    string ProcessNumbering(string line, ref int currentPageNumber, ref int currentVotingCard, PageNumberingAnalysis pageNumberingAnalysis);
}
