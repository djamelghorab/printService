// (c) Copyright 2025 Swiss Post Ltd.

using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace Impression.Business.Render.Numbering;

public class VotingCardNumbering
{
    private readonly Regex _regex;
    private readonly string _numberingFormat;

    public VotingCardNumbering(Regex regex, string numberingFormat)
    {
        _regex = regex;
        _numberingFormat = numberingFormat;
    }

    public VotingCardNumberingAnalysis Analyse(Stream inputStream)
    {
        var votingCardNumberingAnalysis = new VotingCardNumberingAnalysis();

        using (var reader = new StreamReader(inputStream,
            encoding: Encoding.UTF8,
            detectEncodingFromByteOrderMarks: true,
            bufferSize: 1024,
            leaveOpen: true))
        {
            while (true)
            {
                string line = reader.ReadLine();

                if (line == null)
                {
                    break;
                }

                if (_regex.IsMatch(line))
                {
                    votingCardNumberingAnalysis.Data.Add(line);
                }
            }
        }

        votingCardNumberingAnalysis = Process(votingCardNumberingAnalysis);

        inputStream.Seek(0, SeekOrigin.Begin);
        return votingCardNumberingAnalysis;
    }

    private VotingCardNumberingAnalysis Process(VotingCardNumberingAnalysis votingCardNumberingAnalysis)
    {
        int pageNumber = 1;

        for (int i = 0; i < votingCardNumberingAnalysis.Data.Count; i++)
        {
            string line = votingCardNumberingAnalysis.Data[i];
            bool firstPage = IsFirstPage(line);
            string result = string.Format(_numberingFormat, string.Empty);

            if (firstPage)
            {
                pageNumber = 1;
                bool hasAppendix = HasAppendix(i + 2, votingCardNumberingAnalysis.Data);

                if (hasAppendix)
                {
                    result = string.Format(_numberingFormat, pageNumber);
                }
            }
            else
            {
                pageNumber++;

                if (pageNumber == 2)
                {
                    bool hasAppendix = HasAppendix(i + 1, votingCardNumberingAnalysis.Data);

                    if (hasAppendix)
                    {
                        result = string.Format(_numberingFormat, pageNumber);
                    }
                }
                else
                {
                    result = string.Format(_numberingFormat, pageNumber);
                }
            }

            votingCardNumberingAnalysis.Data[i] = result;
        }

        return votingCardNumberingAnalysis;
    }

    public string Renumbering(string line, ref VotingCardNumberingAnalysis votingCardNumberingAnalysis)
    {
        if (_regex.IsMatch(line))
        {
            line = votingCardNumberingAnalysis.Data[0];
            votingCardNumberingAnalysis.Data.RemoveAt(0);
        }

        return line;
    }

    private bool IsFirstPage(string line)
    {
        //(XXX_NUM_CER_XXX0) t
        //----------------^--- On verifie la valeur de ce caractère
        return line[16].Equals('0');
    }

    private bool HasAppendix(int i, List<string> analysisData)
    {
        return i >= 0 && i < analysisData.Count && !IsFirstPage(analysisData[i]);
    }
}
