// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Configuration.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace Impression.Business.Render.PageNumbering;

public class PageNumberingProcessor : IPageNumberingProcessor
{
    private readonly IPostScriptProcessorConfig _postScriptProcessorConfig;
    private readonly Regex _pageNumberingRegex;

    public int InitialPageNumber { get; private set; } = 1;
    public int InitialVotingCardIndex { get; private set; } = -1;

    public PageNumberingProcessor(IPostScriptProcessorConfig postScriptProcessorConfig)
    {
        _postScriptProcessorConfig = postScriptProcessorConfig;

        if (!postScriptProcessorConfig.PageNumberingEnabled)
        {
            return;
        }

        _pageNumberingRegex = new Regex(
            postScriptProcessorConfig.PageNumberingRegex,
            RegexOptions.Compiled,
            TimeSpan.FromSeconds(1));
    }

    public PageNumberingAnalysis Analyse(Stream inputStream)
    {
        if (!_postScriptProcessorConfig.PageNumberingEnabled || inputStream == null)
        {
            return new PageNumberingAnalysis();
        }

        // List containing the number of page for a document:
        // <line number, line type ("XX_NUM...")>
        var pageCounts = new List<long>();

        using (var reader = new StreamReader(inputStream,
            encoding: Encoding.UTF8,
            detectEncodingFromByteOrderMarks: true,
            bufferSize: 1024,
            leaveOpen: true))
        {
            long currentCount = 0;

            while (reader.ReadLine() is string line)
            {
                var match = _pageNumberingRegex.Match(line);

                if (!match.Success)
                {
                    continue;
                }

                string index = match.Groups["reset"].Value;

                if (index == "0")
                {
                    if (currentCount > 0)
                    {
                        pageCounts.Add(currentCount);
                    }
                    currentCount = 1; // The current page counts as the first
                }
                else
                {
                    currentCount++;
                }
            }

            if (currentCount > 0)
            {
                pageCounts.Add(currentCount);
            }
        }

        inputStream.Seek(0, SeekOrigin.Begin);

        return new()
        {
            TotalPagesPerVotingCard = pageCounts
        };
    }

    public string ProcessNumbering(string line, ref int currentPageNumber, ref int currentVotingCard, PageNumberingAnalysis pageNumberingAnalysis)
    {
        if (!_postScriptProcessorConfig.PageNumberingEnabled)
        {
            return line;
        }

        int pageNumber = currentPageNumber;
        int votingCard = currentVotingCard;

        if (_pageNumberingRegex.IsMatch(line))
        {
            line = _pageNumberingRegex.Replace(line, m =>
            {
                // XXX_NUM_XXX 0
                // ------------^ We check the value of this character
                bool isFirstPage = m.Groups["reset"].Value == "0";

                if (isFirstPage)
                {
                    pageNumber = InitialPageNumber;
                    votingCard++;
                }
                else
                {
                    pageNumber++;
                }

                long totalPages = pageNumberingAnalysis.TotalPagesPerVotingCard[votingCard];
                return string.Format("({0,10}/{1}) t", pageNumber, totalPages);
            });
        }

        currentVotingCard = votingCard;
        currentPageNumber = pageNumber;
        return line;
    }
}
