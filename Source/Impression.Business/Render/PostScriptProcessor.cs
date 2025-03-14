// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.Render.ContinuedBack;
using Impression.Business.Render.Numbering;
using Impression.Business.Utils.Ext;
using Impression.CantonConfiguration.Interfaces;
using System;
using System.IO;
using System.Text.RegularExpressions;

namespace Impression.Business.Render;

public class PostScriptProcessor
{
    private readonly IContinuedBackPage _continuedBackPage;
    private readonly IPageNumberConfig _pageNumberConfig;
    private readonly VotingCardNumbering _votingCardNumbering;

    private readonly Regex _primaryNumberingRegex;
    private readonly Regex _secondaryNumberingRegex;
    private readonly int _numberingReset;

    public PostScriptProcessor(
        IContinuedBackPage continuedBackPage,
        IPageNumberConfig pageNumberConfig,
        IPostScriptProcessorConfig postScriptProcessorConfig
        ) : this(continuedBackPage, pageNumberConfig, postScriptProcessorConfig, null)
    {
    }

    public PostScriptProcessor(
        IContinuedBackPage continuedBackPage,
        IPageNumberConfig pageNumberConfig,
        IPostScriptProcessorConfig postScriptProcessorConfig,
        VotingCardNumbering votingCardNumbering)
    {
        _continuedBackPage = continuedBackPage;
        _pageNumberConfig = pageNumberConfig;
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
        var pageCounter = new PageCounter();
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

            //Attention aucune ligne ne doit avoir été supprimée ou rajouté au stream avant cette méthode
            if (_continuedBackPage.ShouldRemove(readLineCounted, continuedBackPageAnalysis))
            {
                continue;
            }

            line = votingCardNumberingAnalysis != null
                ? _votingCardNumbering.Renumbering(line, ref votingCardNumberingAnalysis)
                : PrimaryNumbering(line, ref numbering);

            line = SecondaryNumbering(line, ref pageNumber);

            line = PageCount(line, ref pageCounter, out bool write);

            if (write)
            {
                writer.Write(line + "\n");
            }
        }

        return true;
    }

    private string PageCount(string line, ref PageCounter pageCounter, out bool write)
    {
        if (pageCounter.Capture >= 7)
        {
            pageCounter = new PageCounter();
        }

        if (pageCounter.Capture == 0 && line == _pageNumberConfig.PsPageNumberCapture1)
        {
            pageCounter.Capture++; //1
        }

        if (pageCounter.Capture == 1 && line == _pageNumberConfig.PsPageNumberCapture2)
        {
            pageCounter.Capture++; //2
        }

        if (pageCounter.Capture == 2 && line == _pageNumberConfig.PsPageNumberCapture3)
        {
            pageCounter.Capture++; //3
        }

        LastPageMatch(line, pageCounter);

        if (pageCounter.Capture == 4 && line == _pageNumberConfig.PsPageNumberCapture5)
        {
            pageCounter.Capture++; //5
        }

        line = FirstPageMatch(line, pageCounter);

        if (pageCounter.Capture == 6 && line == _pageNumberConfig.PsPageNumberCapture7)
        {
            pageCounter.Capture++; //7
        }

        write = pageCounter.Capture <= 3 || pageCounter.Capture >= 6;
        return line;
    }

    private string FirstPageMatch(string line, PageCounter pageCounter)
    {
        var firstPageMatch = _pageNumberConfig.PsPageNumberCapture6.Match(line);

        if (pageCounter.Capture == 5 && firstPageMatch.Success)
        {
            pageCounter.Capture++; //6
            pageCounter.FirstPage = firstPageMatch.IntGroup("firstpage");
            pageCounter.BannerStart = firstPageMatch.IntGroup("bannerstart");
            pageCounter.BannerEnd = firstPageMatch.IntGroup("bannerend");

            int total = (pageCounter.LastPage + 1 - pageCounter.FirstPage - pageCounter.BannerStart - pageCounter.BannerEnd) / 2;
            line = string.Format("({0}) t", total);
        }

        return line;
    }

    private void LastPageMatch(string line, PageCounter pageCounter)
    {
        var lastPageMatch = _pageNumberConfig.PsPageNumberCapture4.Match(line);

        if (pageCounter.Capture == 3 && lastPageMatch.Success)
        {
            pageCounter.Capture++; //4
            pageCounter.LastPage = lastPageMatch.IntGroup("lastpage");
        }
    }

    private string PrimaryNumbering(string line, ref int pageNumber)
    {
        int number = pageNumber;

        if (_primaryNumberingRegex.IsMatch(line))
        {
            line = _primaryNumberingRegex.Replace(line, m =>
            {
                //XXX_NUM_XXX 0
                //------------^ Check this character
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
