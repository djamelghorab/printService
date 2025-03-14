// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Register;
using Impression.Bo.VotingCard;
using Impression.Generated.IndexRecordXml;
using Impression.Generated.MunicipalitiesXml;

namespace Impression.Business.IndexRecord;

public class IndexRecordAbraxasMerger
{
    private readonly IndexRecordCommonMerger _indexRecordCommonMerger;

    public IndexRecordAbraxasMerger(IndexRecordCommonMerger indexRecordCommonMerger)
    {
        _indexRecordCommonMerger = indexRecordCommonMerger;
    }

    public void Merge(
        VotingCardLayout votingCard,
        IndexRecordAbraxas indexRecord,
        Municipality municipality)
    {
        if (votingCard == null)
        {
            return;
        }

        if (indexRecord == null)
        {
            votingCard.FirstPageIndexRecordAbraxas = string.Empty;
            votingCard.RemainingPagesIndexRecordAbraxas = string.Empty;
            return;
        }

        if (municipality == null)
        {
            return;
        }

        var indexRecordStructure = new IndexRecordAbraxasStructure
        {
            Header = indexRecord.Header,
            Separator = indexRecord.Separator,
            CantonLabel = indexRecord.Canton.Label,
            CantonValue = indexRecord.Canton.Value,
            DocIdValue = GetDocIdValue(indexRecord, votingCard),
            CustomerLabel = indexRecord.Customer.Label,
            CustomerValue = votingCard.MunicipalityId,
            GrammageLabel = indexRecord.Grammage.Label,
            GrammageValue = indexRecord.Grammage.FirstPageValue,
            PrintingLabel = indexRecord.Printing.Label,
            PrintingValue = indexRecord.Printing.Value,
            IdLabel = indexRecord.Id.Label,
            IdValue = votingCard.VoterIdentification,
            PpLabel = indexRecord.PP.Label,
            TypeMailLabel = indexRecord.TypeMail.Label,
            TypeMailValue = _indexRecordCommonMerger.GetPriorityTypeMailValue(indexRecord.TypeMail, votingCard),
            OutgoingMailLabel = indexRecord.SendingMail.Label,
            OutgoingMailValue = GetOutgoingMailValue(indexRecord, municipality),
            ReturnMailLabel = indexRecord.WaybackMail.Label,
            ReturnMailValue = GetReturnMailValue(indexRecord, municipality),
            AnnexesLabel = indexRecord.Annexes.Label,
            AnnexesValue = _indexRecordCommonMerger.GetAnnexesValue(indexRecord.Annexes, votingCard),
            AdditionalInformationLabel = indexRecord.AdditionalInformation.Label,
            AdditionalInformationValue = votingCard.AdditionalInformationValue,
        };

        string firstPageIndexRecord = GetFirstPageIndexRecord(indexRecord, indexRecordStructure);
        string remainingPagesIndexRecord = GetRemainingPageIndexRecord(indexRecord, indexRecordStructure);

        votingCard.FirstPageIndexRecordAbraxas = firstPageIndexRecord;
        votingCard.RemainingPagesIndexRecordAbraxas = remainingPagesIndexRecord;
    }

    internal string GetFirstPageIndexRecord(IndexRecordAbraxas indexRecord,
        IndexRecordAbraxasStructure indexRecordStructure)
    {
        indexRecordStructure.GrammageValue = indexRecord.Grammage.FirstPageValue;
        indexRecordStructure.PpValue = indexRecord.PP.FirstPageValue;
        return FormatIndexRecord(indexRecordStructure);
    }

    internal string GetRemainingPageIndexRecord(IndexRecordAbraxas indexRecord,
        IndexRecordAbraxasStructure indexRecordStructure)
    {
        indexRecordStructure.GrammageValue = indexRecord.Grammage.RemainingPagesValue;
        indexRecordStructure.PpValue = indexRecord.PP.RemainingPagesValue;
        return FormatIndexRecord(indexRecordStructure);
    }

    internal string GetDocIdValue(IndexRecordAbraxas indexRecord,
        VotingCardLayout votingCard)
    {
        if (votingCard.VoterType == VoterType.SwissResident)
        {
            return indexRecord.DocId.SWISSRESIDENT;
        }
        else if (votingCard.VoterType == VoterType.SwissAbroad)
        {
            return indexRecord.DocId.SWISSABROAD;
        }
        else
        {
            return string.Empty;
        }
    }

    internal string GetOutgoingMailValue(
        IndexRecordAbraxas indexRecord,
        Municipality municipality)
    {
        string outgoingMailValue = indexRecord.SendingMail.DefaultValue;

        if (municipality.IndexRecord != null && !string.IsNullOrEmpty(municipality.IndexRecord.SendingMailValue))
        {
            return municipality.IndexRecord.SendingMailValue;
        }

        return outgoingMailValue;
    }

    internal string GetReturnMailValue(
        IndexRecordAbraxas indexRecord,
        Municipality municipality)
    {
        string returnMailValue = indexRecord.WaybackMail.DefaultValue;

        if (municipality.IndexRecord != null && !string.IsNullOrEmpty(municipality.IndexRecord.WaybackMailValue))
        {
            return municipality.IndexRecord.WaybackMailValue;
        }

        return returnMailValue;
    }

    internal string FormatIndexRecord(IndexRecordAbraxasStructure indexRecordStructure)
    {
        string format =
            "{0}{1}" +
            "{2}{1}" +
            "{3}{4}{1}" +
            "{5}{6}{1}" +
            "{7}{8}{1}" +
            "{9}{10}{1}" +
            "{11}{12}{1}" +
            "{13}{14}{1}" +
            "{15}{16}{1}" +
            "{17}{18}{1}" +
            "{19}{20}{1}" +
            "{21}{22}{1}" +
            "{23}{24}{1}";

        string result = string.Format(format,
            indexRecordStructure.Header,
            indexRecordStructure.Separator,
            indexRecordStructure.DocIdValue,
            indexRecordStructure.CantonLabel, indexRecordStructure.CantonValue,
            indexRecordStructure.CustomerLabel, indexRecordStructure.CustomerValue,
            indexRecordStructure.GrammageLabel, indexRecordStructure.GrammageValue,
            indexRecordStructure.PrintingLabel, indexRecordStructure.PrintingValue,
            indexRecordStructure.IdLabel, indexRecordStructure.IdValue,
            indexRecordStructure.PpLabel, indexRecordStructure.PpValue,
            indexRecordStructure.TypeMailLabel, indexRecordStructure.TypeMailValue,
            indexRecordStructure.OutgoingMailLabel, indexRecordStructure.OutgoingMailValue,
            indexRecordStructure.ReturnMailLabel, indexRecordStructure.ReturnMailValue,
            indexRecordStructure.AnnexesLabel, indexRecordStructure.AnnexesValue,
            indexRecordStructure.AdditionalInformationLabel, indexRecordStructure.AdditionalInformationValue);

        return result;
    }
}
