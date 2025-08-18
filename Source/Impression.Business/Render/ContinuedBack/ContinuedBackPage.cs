// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Configuration.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace Impression.Business.Render.ContinuedBack;

public class ContinuedBackPage : IContinuedBackPage
{
    private readonly IPostScriptProcessorConfig _postScriptProcessorConfig;
    private readonly Regex _firstPageRegex;
    private readonly Regex _continuedOnBackPageRegex;
    private readonly Regex _continuedOnNextPageRegex;
    private readonly Regex _blankPageRegex;

    private readonly int _negativeOffset;
    private readonly int _positiveOffset;
    /// <summary>
    /// 0 :(Fortsetzung auf der R\374ckseite) t
    /// 1 :ET
    /// 2 :GR
    /// 3 :%FOPBeginSVG
    /// 4 :GS
    /// 5 :[0.07653 0 0 0.07653 213.45 2.655] CT
    /// 6 :GS
    /// 7 :N
    /// 8 :95 50 M
    /// 9 :5 95 L
    /// 10:5 5 L
    /// 11:cp
    /// 12:f
    /// 13:GR
    /// 14:GR
    /// 15:%FOPEndSVG
    /// </summary>

    public ContinuedBackPage(IPostScriptProcessorConfig postScriptProcessorConfig)
    {
        _postScriptProcessorConfig = postScriptProcessorConfig;

        if (!postScriptProcessorConfig.ContinuedBackPageEnabled)
        {
            return;
        }

        _firstPageRegex = new Regex(
            _postScriptProcessorConfig.FirstPageRegex,
            RegexOptions.Compiled,
            TimeSpan.FromSeconds(1));
        _continuedOnBackPageRegex = new Regex(
            postScriptProcessorConfig.ContinuedOnBackPageRegex,
            RegexOptions.Compiled,
            TimeSpan.FromSeconds(1));
        _continuedOnNextPageRegex = new Regex(
            postScriptProcessorConfig.ContinuedOnNextPageRegex,
            RegexOptions.Compiled,
            TimeSpan.FromSeconds(1));
        _blankPageRegex = new Regex(
            postScriptProcessorConfig.BlankPageRegex,
            RegexOptions.Compiled,
            TimeSpan.FromSeconds(1));

        _negativeOffset = postScriptProcessorConfig.ContinuedBackPageRemoveNegativeOffset;
        _positiveOffset = postScriptProcessorConfig.ContinuedBackPageRemovePositiveOffset;
    }

    public ContinuedBackPageAnalysis Analyse(Stream inputStream)
    {
        if (!_postScriptProcessorConfig.ContinuedBackPageEnabled || inputStream == null)
        {
            return new ContinuedBackPageAnalysis();
        }

        // List containing tuples in the form:
        // <line number, line type>
        var linesMatchingRegex = new List<Tuple<long, MatchingLineType>>();
        long linesReadCounter = 0;

        using (var reader = new StreamReader(inputStream,
            encoding: Encoding.UTF8,
            detectEncodingFromByteOrderMarks: true,
            bufferSize: 1024,
            leaveOpen: true))
        {
            while (true)
            {
                string line = reader.ReadLine();
                linesReadCounter++;

                if (line == null)
                {
                    var tupleLineType = new Tuple<long, MatchingLineType>(linesReadCounter, MatchingLineType.EndOfDocument);
                    linesMatchingRegex.Add(tupleLineType);
                    break;
                }
                if (_firstPageRegex.IsMatch(line))
                {
                    var tupleLineType = new Tuple<long, MatchingLineType>(linesReadCounter, MatchingLineType.FirstPage);
                    linesMatchingRegex.Add(tupleLineType);
                }
                else if (_continuedOnBackPageRegex.IsMatch(line))
                {
                    var tupleLineType = new Tuple<long, MatchingLineType>(linesReadCounter, MatchingLineType.ContinuedOnBackPage);
                    linesMatchingRegex.Add(tupleLineType);
                }
                else if (_continuedOnNextPageRegex.IsMatch(line))
                {
                    var tupleLineType = new Tuple<long, MatchingLineType>(linesReadCounter, MatchingLineType.ContinuedOnNextPage);
                    linesMatchingRegex.Add(tupleLineType);
                }
                else if (_blankPageRegex.IsMatch(line))
                {
                    var tupleLineType = new Tuple<long, MatchingLineType>(linesReadCounter, MatchingLineType.BlankPage);
                    linesMatchingRegex.Add(tupleLineType);
                }
            }
        }

        inputStream.Seek(0, SeekOrigin.Begin);
        return GetLinesToRemove(linesMatchingRegex);
    }

    private ContinuedBackPageAnalysis GetLinesToRemove(List<Tuple<long, MatchingLineType>> linesMatchingRegex)
    {
        var continuedBackPageAnalysis = new ContinuedBackPageAnalysis();

        for (int i = 0; i < linesMatchingRegex.Count - 1; i++)
        {
            var currentTuple = linesMatchingRegex[i];
            long currentLine = currentTuple.Item1;
            var currentType = currentTuple.Item2;

            // Is this the line containing "Continued on back" or "Continued on next page"?
            if (currentType == MatchingLineType.ContinuedOnBackPage || currentType == MatchingLineType.ContinuedOnNextPage)
            {
                var nextTuple = linesMatchingRegex[i + 1];
                var nextType = nextTuple.Item2;

                // Is there a "XXX_BLANK_PAGE_XXX" or "XXX_FIRST_PAGE_XXX" immediately after or is it the last page of the document ?
                if (nextType == MatchingLineType.BlankPage || nextType == MatchingLineType.FirstPage || nextType == MatchingLineType.EndOfDocument)
                {
                    // Add the lines that need to be removed around the "Continued on back/next page" line
                    for (int j = _negativeOffset; j <= _positiveOffset; j++)
                    {
                        continuedBackPageAnalysis.LinesToRemove.Add(currentLine + j);
                    }
                }
            }
        }

        return continuedBackPageAnalysis;
    }

    public bool ShouldRemove(long lineNumber, ContinuedBackPageAnalysis analysis)
    {
        if (!_postScriptProcessorConfig.ContinuedBackPageEnabled)
        {
            return false;
        }

        return analysis.LinesToRemove.Contains(lineNumber);
    }
}
