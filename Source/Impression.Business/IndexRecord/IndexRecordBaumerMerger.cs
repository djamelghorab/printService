// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.VotingCard;
using Impression.Generated.IndexRecordXml;

namespace Impression.Business.IndexRecord;

public partial class IndexRecordBaumerMerger
{
    private readonly IndexRecordCommonMerger _indexRecordCommonMerger;

    public IndexRecordBaumerMerger(IndexRecordCommonMerger indexRecordCommonMerger)
    {
        _indexRecordCommonMerger = indexRecordCommonMerger;
    }

    public void Merge(
        VotingCardLayout votingCard,
        IndexRecordBaumer indexRecord)
    {
        if (votingCard == null)
        {
            return;
        }

        votingCard.FirstPageIndexRecordBaumer = string.Empty;
        votingCard.RemainingPagesIndexRecordBaumer = string.Empty;

        if (indexRecord == null)
        {
            return;
        }

        votingCard.FirstPageIndexRecordBaumer = GetFirstPageIndexRecord(votingCard, indexRecord);
        votingCard.RemainingPagesIndexRecordBaumer = GetRemainingPageIndexRecord(votingCard, indexRecord);
    }

    internal string GetFirstPageIndexRecord(
        VotingCardLayout votingCard,
        IndexRecordBaumer indexRecord)
    {
        return GetIndexRecord(votingCard,
            indexRecord,
            indexRecord.Grammage.FirstPageValue);
    }

    internal string GetRemainingPageIndexRecord(
        VotingCardLayout votingCard,
        IndexRecordBaumer indexRecord)
    {
        return GetIndexRecord(votingCard,
            indexRecord,
            indexRecord.Grammage.RemainingPagesValue);
    }

    internal string GetIndexRecord(
        VotingCardLayout votingCard,
        IndexRecordBaumer indexRecord,
        string grammage)
    {
        var structureBase = IndexRecordStructureBase(votingCard,
            indexRecord);

        structureBase.Grammage = grammage;

        string result = FormatIndexRecord(structureBase);
        return result;
    }

    internal IndexRecordBaumerStructure IndexRecordStructureBase(
        VotingCardLayout votingCard,
        IndexRecordBaumer indexRecord)
    {
        var indexRecordStructure = new IndexRecordBaumerStructure
        {
            Header = indexRecord.Header,
            Separator = indexRecord.Separator,
            PrintingIsDuplex = GetPrintingIsDuplex(indexRecord.PrintingIsDuplex),
            VoterIdentification = votingCard.VoterIdentification,
            Grammage = string.Empty,
            TypeMail = _indexRecordCommonMerger.GetPriorityTypeMailValue(indexRecord.TypeMail, votingCard),
            FirstName = votingCard.FirstName,
            LastName = votingCard.LastName,
            PostOfficeBox = votingCard.PostOfficeBox,
            StreetHouseNumberDwellingNumber = votingCard.StreetHouseNumberDwellingNumber,
            Country = votingCard.Country,
            ZipCode = votingCard.ZipCode,
            Town = votingCard.Town,
            Annexes = _indexRecordCommonMerger.GetAnnexesValue(indexRecord.Annexes, votingCard),
            VotingCardId = votingCard.VotingCardId,
            Footer = indexRecord.Footer,
        };

        return indexRecordStructure;
    }

    internal string GetPrintingIsDuplex(bool printingIsDuplex)
    {
        return printingIsDuplex.ToString();
    }

    internal string FormatIndexRecord(IndexRecordBaumerStructure indexRecordStructure)
    {
        string result = string.Empty;

        if (indexRecordStructure == null)
        {
            return result;
        }

        result += $"{indexRecordStructure.Header}{indexRecordStructure.Separator}";
        result += $"{indexRecordStructure.PrintingIsDuplex}{indexRecordStructure.Separator}";
        result += $"{indexRecordStructure.VoterIdentification}{indexRecordStructure.Separator}{indexRecordStructure.Separator}";
        // Two separators in a row because OUTPUT_RUN_ID must not be displayed
        // Refer to the specification if needed
        result += $"{indexRecordStructure.Grammage}{indexRecordStructure.Separator}";
        result += $"{indexRecordStructure.TypeMail}{indexRecordStructure.Separator}";
        result += $"{indexRecordStructure.FirstName}{indexRecordStructure.Separator}";
        result += $"{indexRecordStructure.LastName}{indexRecordStructure.Separator}";
        result += $"{indexRecordStructure.PostOfficeBox}{indexRecordStructure.Separator}";
        result += $"{indexRecordStructure.StreetHouseNumberDwellingNumber}{indexRecordStructure.Separator}";
        result += $"{indexRecordStructure.Country}{indexRecordStructure.Separator}";
        result += $"{indexRecordStructure.ZipCode}{indexRecordStructure.Separator}";
        result += $"{indexRecordStructure.Town}{indexRecordStructure.Separator}{indexRecordStructure.Separator}{indexRecordStructure.Separator}";
        // Three separators in a row (because POST_ITEM_ID and BTR_PERSID must not be displayed)
        result += $"{indexRecordStructure.Annexes}{indexRecordStructure.Separator}";
        result += $"{indexRecordStructure.VotingCardId}{indexRecordStructure.Separator}";
        result += $"{indexRecordStructure.Footer}";

        return result;
    }
}
