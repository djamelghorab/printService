using Impression.Bo.CarteVote;
using Impression.Generated.IndexRecordXml;

namespace Impression.Business.IndexRecord;

public partial class IndexRecordBaumerMerger
{
    private readonly IndexRecordCommonMerger _commonMerger;

    public IndexRecordBaumerMerger(IndexRecordCommonMerger commonMerger)
    {
        _commonMerger = commonMerger;
    }

    public void Merge(CarteVote carteVote,
        IndexRecordBaumer indexRecord)
    {
        if (carteVote == null)
        {
            return;
        }

        carteVote.FirstPageIndexRecordBaumer = string.Empty;
        carteVote.RemainingPagesIndexRecordBaumer = string.Empty;

        if (indexRecord == null)
        {
            return;
        }

        carteVote.FirstPageIndexRecordBaumer = GetFirstPageIndexRecord(carteVote, indexRecord);
        carteVote.RemainingPagesIndexRecordBaumer = GetRemainingPageIndexRecord(carteVote, indexRecord);
    }

    internal string GetFirstPageIndexRecord(CarteVote carteVote,
        IndexRecordBaumer indexRecord)
    {
        return GetIndexRecord(carteVote,
            indexRecord,
            indexRecord.Grammage.FirstPageValue);
    }

    internal string GetRemainingPageIndexRecord(CarteVote carteVote,
        IndexRecordBaumer indexRecord)
    {
        return GetIndexRecord(carteVote,
            indexRecord,
            indexRecord.Grammage.RemainingPagesValue);
    }

    internal string GetIndexRecord(CarteVote carteVote,
        IndexRecordBaumer indexRecord,
        string grammage)
    {
        var structureBase = IndexRecordStructureBase(carteVote,
            indexRecord);

        structureBase.Grammage = grammage;

        string result = FormatIndexRecord(structureBase);
        return result;
    }

    internal IndexRecordBaumerStructure IndexRecordStructureBase(CarteVote carteVote,
        IndexRecordBaumer indexRecord)
    {
        var indexRecordStructure = new IndexRecordBaumerStructure
        {
            Header = indexRecord.Header,
            Separator = indexRecord.Separator,
            PrintingIsDuplex = GetPrintingIsDuplex(indexRecord.PrintingIsDuplex),
            VoterIdentification = carteVote.VoterIdentification,
            Grammage = string.Empty,
            TypeMail = _commonMerger.GetTypeMailValue(indexRecord.TypeMail, carteVote),
            FirstName = carteVote.FirstName,
            LastName = carteVote.LastName,
            PostOfficeBox = carteVote.PostOfficeBox,
            StreetHouseNumberDwellingNumber = carteVote.StreetHouseNumberDwellingNumber,
            Country = carteVote.Country,
            ZipCode = carteVote.ZipCode,
            Town = carteVote.Town,
            Annexes = _commonMerger.GetAnnexesValue(indexRecord.Annexes, carteVote),
            VotingCardId = carteVote.VotingCardId,
            Footer = indexRecord.Footer,
        };

        return indexRecordStructure;
    }

    internal string GetPrintingIsDuplex(bool printingIsDuplex)
    {
        return printingIsDuplex.ToString();
    }

    internal string FormatIndexRecord(IndexRecordBaumerStructure ir)
    {
        string result = string.Empty;

        if (ir == null)
        {
            return result;
        }

        result += $"{ir.Header}{ir.Separator}";
        result += $"{ir.PrintingIsDuplex}{ir.Separator}";
        result += $"{ir.VoterIdentification}{ir.Separator}{ir.Separator}";
        //Deux séparateur à la suite car OUTPUT_RUN_ID ne doit pas être affiché
        //Se référer à la spécification si besoins
        result += $"{ir.Grammage}{ir.Separator}";
        result += $"{ir.TypeMail}{ir.Separator}";
        result += $"{ir.FirstName}{ir.Separator}";
        result += $"{ir.LastName}{ir.Separator}";
        result += $"{ir.PostOfficeBox}{ir.Separator}";
        result += $"{ir.StreetHouseNumberDwellingNumber}{ir.Separator}";
        result += $"{ir.Country}{ir.Separator}";
        result += $"{ir.ZipCode}{ir.Separator}";
        result += $"{ir.Town}{ir.Separator}{ir.Separator}{ir.Separator}";
        //Trois séparateurs à la suite (car POST_ITEM_ID et BTR_PERSID ne doivent pas être affichés)
        result += $"{ir.Annexes}{ir.Separator}";
        result += $"{ir.VotingCardId}{ir.Separator}";
        result += $"{ir.Footer}";

        return result;
    }
}
