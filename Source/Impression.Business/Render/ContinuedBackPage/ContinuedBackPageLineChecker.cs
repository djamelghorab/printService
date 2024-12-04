using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace Impression.Business.Render.ContinuedBackPage;

public class ContinuedBackPageLineChecker : IContinuedBackPage
{
    private const string ContinuedBackPage = @"\(Fortsetzung auf der R\\374ckseite\) t";
    private const string RemovePreviousBackPage = @"\[\(XXX_REMOVE_PREVIOUS_BACK_P\) 888 \(AGE_XXX\)\] TJ";

    private readonly bool _active;

    private readonly Regex _continuedBackPageRegex;
    private readonly Regex _removePreviousBackPageRegex;

    private const int NegativOffset = 0;
    private const int PositivOffset = 15;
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

    public ContinuedBackPageLineChecker(bool active)
    {
        _continuedBackPageRegex = new Regex(ContinuedBackPage, RegexOptions.Compiled);
        _removePreviousBackPageRegex = new Regex(RemovePreviousBackPage, RegexOptions.Compiled);
        _active = active;
    }

    public ContinuedBackPageAnalyse Analyse(Stream instream)
    {
        if (!_active || instream == null)
        {
            return new ContinuedBackPageAnalyse();
        }

        //Liste contenant des tuples sous la forme :
        //<numéro de ligne, type de ligne ("suite au dos" ou "XXX_REMOVE...")>
        var linesMatchingRegex = new List<Tuple<long, MatchingLineTypeEnum>>();
        long numLineRead = 0;

        using (var reader = new StreamReader(instream,
            encoding: Encoding.UTF8,
            detectEncodingFromByteOrderMarks: true,
            bufferSize: 1024,
            leaveOpen: true))
        {
            while (true)
            {
                string line = reader.ReadLine();
                numLineRead++;
                if (line == null)
                {
                    break;
                }

                if (_continuedBackPageRegex.IsMatch(line))
                {
                    var tupleLineType = new Tuple<long, MatchingLineTypeEnum>(numLineRead, MatchingLineTypeEnum.Continued);
                    linesMatchingRegex.Add(tupleLineType);
                }
                else if (_removePreviousBackPageRegex.IsMatch(line))
                {
                    var tupleLineType = new Tuple<long, MatchingLineTypeEnum>(numLineRead, MatchingLineTypeEnum.RemovePrevious);
                    linesMatchingRegex.Add(tupleLineType);
                }
            }
        }

        instream.Seek(0, SeekOrigin.Begin);
        return GetLinesToRemove(linesMatchingRegex);
    }

    private ContinuedBackPageAnalyse GetLinesToRemove(List<Tuple<long, MatchingLineTypeEnum>> linesMatchingRegex)
    {
        var analyse = new ContinuedBackPageAnalyse();

        for (int i = 0; i < linesMatchingRegex.Count - 1; i++)
        {
            var currentTuple = linesMatchingRegex[i];
            long currentLine = currentTuple.Item1;
            var currentType = currentTuple.Item2;

            //Est-ce que c'est la ligne contenant "Suite au dos" ?
            if (currentType == MatchingLineTypeEnum.Continued)
            {
                var nextTuple = linesMatchingRegex[i + 1];
                var nextType = nextTuple.Item2;

                //Est-ce que l'on retrouve un "XXX_REMOVE_PREVIOUS_XXX" juste après ?
                if (nextType == MatchingLineTypeEnum.RemovePrevious)
                {
                    //On ajoute les lignes qui doivent être suprimmées autour de la ligne "Suite au dos"
                    for (int j = NegativOffset; j <= PositivOffset; j++)
                    {
                        analyse.LinesToRemove.Add(currentLine + j);
                    }
                }
            }
        }

        return analyse;
    }

    public bool ShouldRemove(long lineNumber, ContinuedBackPageAnalyse analyse)
    {
        if (!_active)
        {
            return false;
        }
        return analyse.LinesToRemove.Contains(lineNumber);
    }
}
