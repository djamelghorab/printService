using Impression.Business.Configuration.Interfaces;
using Impression.Business.Render.ContinuedBackPage;
using Impression.Business.Utils.Ext;
using System.IO;
using System.Text.RegularExpressions;

namespace Impression.Business.Render;

public class PsPostProcessor
{
    private readonly IContinuedBackPage _continuedBackPage;
    private readonly INombreDePageConfig _nombreDePageConfig;
    private readonly NumerotationCertificat _numerotationCertificat;

    private readonly Regex _numerotationRegex;
    private readonly Regex _secondeNumerotationRegex;
    private readonly int _numerotationReset;

    public PsPostProcessor(
        IContinuedBackPage continuedBackPage,
        INombreDePageConfig nombreDePageConfig,
        IPsPostProcessorConfig psPostProcessorConfig
        ) : this(continuedBackPage, nombreDePageConfig, psPostProcessorConfig, null)
    {
    }

    public PsPostProcessor(
        IContinuedBackPage continuedBackPage,
        INombreDePageConfig nombreDePageConfig,
        IPsPostProcessorConfig psPostProcessorConfig,
        NumerotationCertificat numerotationCertificat)
    {
        _continuedBackPage = continuedBackPage;
        _nombreDePageConfig = nombreDePageConfig;
        _numerotationCertificat = numerotationCertificat;

        _numerotationRegex = new Regex(psPostProcessorConfig.PsNumerotationRegex, RegexOptions.Compiled);
        _secondeNumerotationRegex = new Regex(psPostProcessorConfig.PsSecondeNumerotationRegex, RegexOptions.Compiled);
        _numerotationReset = psPostProcessorConfig.PsNumerotationReset;
    }

    public bool PostProcess(Stream instream, Stream outstream)
    {
        var continuedBackPageAnalyse = _continuedBackPage.Analyse(instream);

        NumerotationCertificatAnalyse numerotationCertificatAnalyse = null;
        if (_numerotationCertificat != null)
        {
            numerotationCertificatAnalyse = _numerotationCertificat.Analyse(instream);
        }

        return Traitement(instream, outstream, continuedBackPageAnalyse, numerotationCertificatAnalyse);
    }

    private bool Traitement(
        Stream instream,
        Stream outstream,
        ContinuedBackPageAnalyse continuedBackPageAnalyse,
        NumerotationCertificatAnalyse numerotationCertificatAnalyse)
    {
        int numerotation = _numerotationReset;
        int pagenumber = 100000;
        var nombreDePageCounter = new NombreDePageCounter();
        long numLineRead = 0;

        using var reader = new StreamReader(instream);
        using var writer = new StreamWriter(outstream);
        while (true)
        {
            string line = reader.ReadLine();
            numLineRead++;
            if (line == null)
            {
                break;
            }

            //Attention aucune ligne ne doit avoir été supprimée ou rajouté au stream avant cette méthode
            if (_continuedBackPage.ShouldRemove(numLineRead, continuedBackPageAnalyse))
            {
                continue;
            }

            line = numerotationCertificatAnalyse != null
                ? _numerotationCertificat.Renumerote(line, ref numerotationCertificatAnalyse)
                : Numerotation(line, ref numerotation);

            line = SecondeNumerotation(line, ref pagenumber);

            line = NombreDePage(line, ref nombreDePageCounter, out bool write);

            if (write)
            {
                writer.Write(line + "\n");
            }
        }

        return true;
    }

    private string NombreDePage(string line, ref NombreDePageCounter npc, out bool write)
    {
        if (npc.Capture >= 7)
        {
            npc = new NombreDePageCounter();
        }
        if (npc.Capture == 0 && line == _nombreDePageConfig.PsNombreDePageCapture1)
        {
            npc.Capture++; //1
        }
        if (npc.Capture == 1 && line == _nombreDePageConfig.PsNombreDePageCapture2)
        {
            npc.Capture++; //2
        }
        if (npc.Capture == 2 && line == _nombreDePageConfig.PsNombreDePageCapture3)
        {
            npc.Capture++; //3
        }
        var dm = _nombreDePageConfig.PsNombreDePageCapture4.Match(line);
        if (npc.Capture == 3 && dm.Success)
        {
            npc.Capture++; //4
            npc.LastPage = dm.IntGroup("lastpage");
        }
        if (npc.Capture == 4 && line == _nombreDePageConfig.PsNombreDePageCapture5)
        {
            npc.Capture++; //5
        }
        var nm = _nombreDePageConfig.PsNombreDePageCapture6.Match(line);
        if (npc.Capture == 5 && nm.Success)
        {
            npc.Capture++; //6
            npc.FirstPage = nm.IntGroup("firstpage");
            npc.BannerStart = nm.IntGroup("bannerstart");
            npc.BannerEnd = nm.IntGroup("bannerend");

            int total = (npc.LastPage + 1 - npc.FirstPage - npc.BannerStart - npc.BannerEnd) / 2;
            line = string.Format("({0}) t", total);
        }
        if (npc.Capture == 6 && line == _nombreDePageConfig.PsNombreDePageCapture7)
        {
            npc.Capture++; //7
        }
        write = npc.Capture <= 3 || npc.Capture >= 6;
        return line;
    }

    private string Numerotation(string line, ref int numerotation)
    {
        int num = numerotation;
        if (_numerotationRegex.IsMatch(line))
        {
            line = _numerotationRegex.Replace(line, m =>
            {
                bool reset = m.Groups["reset"].Value == "0";
                num = reset ? _numerotationReset : num + 1;
                string format = string.Format("({0,13}) t", num);
                return format;
            });
        }
        numerotation = num;
        return line;
    }

    private string SecondeNumerotation(string line, ref int pagenumber)
    {
        int num = pagenumber;
        if (_secondeNumerotationRegex.IsMatch(line))
        {
            line = _secondeNumerotationRegex.Replace(line, _ =>
            {
                string format = string.Format("({0,7}) t", num);
                num++;
                return format;
            });
        }
        pagenumber = num;
        return line;
    }
}
