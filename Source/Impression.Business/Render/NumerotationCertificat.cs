using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace Impression.Business.Render;

public class NumerotationCertificat
{
    private readonly Regex _regex;
    private readonly string _renumerotationFormater;

    public NumerotationCertificat(Regex regex, string renumerotationFormater)
    {
        _regex = regex;
        _renumerotationFormater = renumerotationFormater;
    }

    public NumerotationCertificatAnalyse Analyse(Stream instream)
    {
        var numerotationCertificationAnalyse = new NumerotationCertificatAnalyse();

        using (var reader = new StreamReader(instream,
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
                    numerotationCertificationAnalyse.Data.Add(line);
                }
            }
        }

        numerotationCertificationAnalyse = Process(numerotationCertificationAnalyse);

        instream.Seek(0, SeekOrigin.Begin);
        return numerotationCertificationAnalyse;
    }

    private NumerotationCertificatAnalyse Process(NumerotationCertificatAnalyse analyse)
    {
        int pageNumber = 1;

        for (int i = 0; i < analyse.Data.Count; i++)
        {
            string line = analyse.Data[i];
            bool firstpage = IsFirstPage(line);

            string result = string.Format(_renumerotationFormater, string.Empty);

            if (firstpage)
            {
                pageNumber = 1;

                bool hasAnnex = HasAnnexPages(i + 2, analyse.Data);
                if (hasAnnex)
                {
                    result = string.Format(_renumerotationFormater, pageNumber);
                }
            }
            else
            {
                pageNumber++;

                if (pageNumber == 2)
                {
                    bool hasAnnex = HasAnnexPages(i + 1, analyse.Data);
                    if (hasAnnex)
                    {
                        result = string.Format(_renumerotationFormater, pageNumber);
                    }
                }
                else
                {
                    result = string.Format(_renumerotationFormater, pageNumber);
                }
            }

            analyse.Data[i] = result;
        }

        return analyse;
    }

    public string Renumerote(string line, ref NumerotationCertificatAnalyse numerotationCertificatAnalyse)
    {
        if (_regex.IsMatch(line))
        {
            line = numerotationCertificatAnalyse.Data[0];
            numerotationCertificatAnalyse.Data.RemoveAt(0);
        }

        return line;
    }

    private bool IsFirstPage(string line)
    {
        //(XXX_NUM_CER_XXX0) t
        //----------------^--- On verifie la valeur de ce caractère
        return line[16].Equals('0');
    }

    private bool HasAnnexPages(int i, List<string> analyseList)
    {
        return i >= 0 && i < analyseList.Count && !IsFirstPage(analyseList[i]);
    }
}
