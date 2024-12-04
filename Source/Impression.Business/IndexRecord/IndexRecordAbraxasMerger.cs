using Impression.Bo.CarteVote;
using Impression.Bo.EvotingConfig.Register;
using Impression.Generated.CommunesXml;
using Impression.Generated.IndexRecordXml;

namespace Impression.Business.IndexRecord;

public class IndexRecordAbraxasMerger
{
    private readonly IndexRecordCommonMerger _commonMerger;

    public IndexRecordAbraxasMerger(IndexRecordCommonMerger commonMerger)
    {
        _commonMerger = commonMerger;
    }

    public void Merge(CarteVote carteVote,
        IndexRecordAbraxas indexRecord,
        Commune commune)
    {
        if (carteVote == null)
        {
            return;
        }

        if (indexRecord == null)
        {
            carteVote.FirstPageIndexRecordAbraxas = string.Empty;
            carteVote.RemainingPagesIndexRecordAbraxas = string.Empty;
            return;
        }

        if (commune == null)
        {
            return;
        }

        var indexRecordStructure = new IndexRecordAbraxasStructure
        {
            Header = indexRecord.Header,
            Separator = indexRecord.Separator,
            CantonLabel = indexRecord.Canton.Label,
            CantonValue = indexRecord.Canton.Value,
            DocIdValue = GetDocIdValue(indexRecord, carteVote),
            CustomerLabel = indexRecord.Customer.Label,
            CustomerValue = carteVote.NoOfsCommune,
            GrammageLabel = indexRecord.Grammage.Label,
            GrammageValue = indexRecord.Grammage.FirstPageValue,
            PrintingLabel = indexRecord.Printing.Label,
            PrintingValue = indexRecord.Printing.Value,
            IdLabel = indexRecord.Id.Label,
            IdValue = carteVote.VoterIdentification,
            PpLabel = indexRecord.PP.Label,
            TypeMailLabel = indexRecord.TypeMail.Label,
            TypeMailValue = _commonMerger.GetTypeMailValue(indexRecord.TypeMail, carteVote),
            SendingMailLabel = indexRecord.SendingMail.Label,
            SendingMailValue = GetSendingMailValue(indexRecord, carteVote, commune),
            WaybackMailLabel = indexRecord.WaybackMail.Label,
            WaybackMailValue = GetWaybackMailValue(indexRecord, carteVote, commune),
            AnnexesLabel = indexRecord.Annexes.Label,
            AnnexesValue = _commonMerger.GetAnnexesValue(indexRecord.Annexes, carteVote),
            AdditionalInformationLabel = indexRecord.AdditionalInformation.Label,
            AdditionalInformationValue = carteVote.RefElecteurFribourg,
        };

        string firstPageIndexRecord = GetFirstPageIndexRecord(indexRecord, indexRecordStructure);
        string remainingpagesIndexRecord = GetRemainingPageIndexRecord(indexRecord, indexRecordStructure);

        carteVote.FirstPageIndexRecordAbraxas = firstPageIndexRecord;
        carteVote.RemainingPagesIndexRecordAbraxas = remainingpagesIndexRecord;
    }

    internal string GetFirstPageIndexRecord(IndexRecordAbraxas indexRecord,
        IndexRecordAbraxasStructure indexRecordStructure)
    {
        indexRecordStructure.GrammageValue = indexRecord.Grammage.FirstPageValue;
        indexRecordStructure.PpValue = indexRecord.PP.FirstPageValue;

        string result = FormatIndexRecord(indexRecordStructure);

        return result;
    }

    internal string GetRemainingPageIndexRecord(IndexRecordAbraxas indexRecord,
        IndexRecordAbraxasStructure indexRecordStructure)
    {
        indexRecordStructure.GrammageValue = indexRecord.Grammage.RemainingPagesValue;
        indexRecordStructure.PpValue = indexRecord.PP.RemainingPagesValue;

        string result = FormatIndexRecord(indexRecordStructure);

        return result;
    }

    internal string GetDocIdValue(IndexRecordAbraxas indexRecord,
        CarteVote carteVote)
    {
        if (carteVote.TypeElecteur == VoterType.SuisseResident)
        {
            return indexRecord.DocId.SWISSRESIDENT;
        }
        else if (carteVote.TypeElecteur == VoterType.SuisseEtranger)
        {
            return indexRecord.DocId.SWISSABROAD;
        }
        else
        {
            return string.Empty;
        }
    }

    internal string GetSendingMailValue(IndexRecordAbraxas indexRecord,
        CarteVote carteVote,
        Commune commune)
    {
        string sendingMailValue = indexRecord.SendingMail.DefaultValue;

        if (commune.IndexRecord != null && !string.IsNullOrEmpty(commune.IndexRecord.SendingMailValue))
        {
            return commune.IndexRecord.SendingMailValue;
        }

        return sendingMailValue;
    }

    internal string GetWaybackMailValue(IndexRecordAbraxas indexRecord,
        CarteVote carteVote,
        Commune commune)
    {
        string waybackMailValue = indexRecord.WaybackMail.DefaultValue;

        if (commune.IndexRecord != null && !string.IsNullOrEmpty(commune.IndexRecord.WaybackMailValue))
        {
            return commune.IndexRecord.WaybackMailValue;
        }

        return waybackMailValue;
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
            indexRecordStructure.SendingMailLabel, indexRecordStructure.SendingMailValue,
            indexRecordStructure.WaybackMailLabel, indexRecordStructure.WaybackMailValue,
            indexRecordStructure.AnnexesLabel, indexRecordStructure.AnnexesValue,
            indexRecordStructure.AdditionalInformationLabel, indexRecordStructure.AdditionalInformationValue);

        return result;
    }
}
