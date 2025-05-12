// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.Render.ContinuedBack;
using Impression.Business.Render.Numbering;
using Impression.Configuration.Interfaces;
using System;
using System.IO;
using System.Text.RegularExpressions;

namespace Impression.Business.Render;

public class PostScriptProcessor
{
    private readonly IContinuedBackPage _continuedBackPage;
    private readonly VotingCardNumbering _votingCardNumbering;

    private readonly Regex _primaryNumberingRegex;
    private readonly Regex _secondaryNumberingRegex;
    private readonly int _numberingReset;

    public PostScriptProcessor(
        IContinuedBackPage continuedBackPage,
        IPostScriptProcessorConfig postScriptProcessorConfig
        ) : this(continuedBackPage, postScriptProcessorConfig, null)
    {
    }

    public PostScriptProcessor(
        IContinuedBackPage continuedBackPage,
        IPostScriptProcessorConfig postScriptProcessorConfig,
        VotingCardNumbering votingCardNumbering)
    {
        _continuedBackPage = continuedBackPage;
        _votingCardNumbering = votingCardNumbering;

        _primaryNumberingRegex = new Regex(postScriptProcessorConfig.PrimaryNumberingRegex, RegexOptions.Compiled, TimeSpan.FromSeconds(1));
        _secondaryNumberingRegex = new Regex(postScriptProcessorConfig.SecondaryNumberingRegex, RegexOptions.Compiled, TimeSpan.FromSeconds(1));
        _numberingReset = postScriptProcessorConfig.NumberingReset;
    }

    public bool PostProcess(Stream inputStream, Stream outputStream)
    {
        var continuedBackPageAnalysis = _continuedBackPage.Analyse(inputStream);
        VotingCardNumberingAnalysis votingCardNumberingAnalysis = null;

        if (_votingCardNumbering != null)
        {
            votingCardNumberingAnalysis = _votingCardNumbering.Analyse(inputStream);
        }

        return Process(inputStream, outputStream, continuedBackPageAnalysis, votingCardNumberingAnalysis);
    }

    private bool Process(
        Stream inputStream,
        Stream outputStream,
        ContinuedBackPageAnalysis continuedBackPageAnalysis,
        VotingCardNumberingAnalysis votingCardNumberingAnalysis)
    {
        int numbering = _numberingReset;
        int pageNumber = 100000;
        long readLineCounted = 0;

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

            line = votingCardNumberingAnalysis != null
                ? _votingCardNumbering.Renumbering(line, ref votingCardNumberingAnalysis)
                : PrimaryNumbering(line, ref numbering);

            line = SecondaryNumbering(line, ref pageNumber);

            writer.Write(line + "\n");
        }

        return true;
    }

    private string PrimaryNumbering(string line, ref int pageNumber)
    {
        int number = pageNumber;

        if (_primaryNumberingRegex.IsMatch(line))
        {
            line = _primaryNumberingRegex.Replace(line, m =>
            {
                // XXX_NUM_XXX 0
                // ------------^ We check the value of this character
                bool reset = m.Groups["reset"].Value == "0";
                number = reset ? _numberingReset : number + 1;
                string format = string.Format("({0,13}) t", number);
                return format;
            });
        }

        pageNumber = number;
        return line;
    }

    private string SecondaryNumbering(string line, ref int pageNumber)
    {
        int number = pageNumber;

        if (_secondaryNumberingRegex.IsMatch(line))
        {
            line = _secondaryNumberingRegex.Replace(line, _ =>
            {
                string format = string.Format("({0,7}) t", number);
                number++;
                return format;
            });
        }

        pageNumber = number;
        return line;
    }
}
