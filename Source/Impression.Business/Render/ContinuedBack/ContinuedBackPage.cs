// (c) Copyright 2025 Swiss Post Ltd.

using Impression.CantonConfiguration.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace Impression.Business.Render.ContinuedBack;

public class ContinuedBackPage : IContinuedBackPage
{
    private readonly bool _active;

    private readonly Regex _continuedBackPageRegex;
    private readonly Regex _removePreviousBackPageRegex;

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

    public ContinuedBackPage(bool active, IPostScriptProcessorConfig postScriptProcessorConfig)
    {
        if (!active)
        {
            return;
        }

        _active = active;
        _continuedBackPageRegex = new Regex(
            postScriptProcessorConfig.ContinuedBackPageRegex,
            RegexOptions.Compiled,
            TimeSpan.FromSeconds(1));
        _removePreviousBackPageRegex = new Regex(
            postScriptProcessorConfig.ContinuedBackPageRemoveRegex,
            RegexOptions.Compiled,
            TimeSpan.FromSeconds(1));
        _negativeOffset = postScriptProcessorConfig.ContinuedBackPageRemoveNegativeOffset;
        _positiveOffset = postScriptProcessorConfig.ContinuedBackPageRemovePositiveOffset;
    }

    public ContinuedBackPageAnalysis Analyse(Stream inputStream)
    {
        if (!_active || inputStream == null)
        {
            return new ContinuedBackPageAnalysis();
        }

        //Liste contenant des tuples sous la forme :
        //<numéro de ligne, type de ligne ("suite au dos" ou "XXX_REMOVE...")>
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
                    break;
                }

                if (_continuedBackPageRegex.IsMatch(line))
                {
                    var tupleLineType = new Tuple<long, MatchingLineType>(linesReadCounter, MatchingLineType.Continued);
                    linesMatchingRegex.Add(tupleLineType);
                }
                else if (_removePreviousBackPageRegex.IsMatch(line))
                {
                    var tupleLineType = new Tuple<long, MatchingLineType>(linesReadCounter, MatchingLineType.RemovePrevious);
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

            //Est-ce que c'est la ligne contenant "Suite au dos" ?
            if (currentType == MatchingLineType.Continued)
            {
                var nextTuple = linesMatchingRegex[i + 1];
                var nextType = nextTuple.Item2;

                //Est-ce que l'on retrouve un "XXX_REMOVE_PREVIOUS_XXX" juste après ?
                if (nextType == MatchingLineType.RemovePrevious)
                {
                    //On ajoute les lignes qui doivent être suprimmées autour de la ligne "Suite au dos"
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
        if (!_active)
        {
            return false;
        }
        return analysis.LinesToRemove.Contains(lineNumber);
    }
}
