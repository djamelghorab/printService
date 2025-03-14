// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.VotingCard;
using Impression.Business.Municipalities;
using Impression.Enums;
using Impression.Generated.IndexRecordXml;
using Impression.Generated.MunicipalitiesXml;
using System.Collections.Generic;

namespace Impression.Business.IndexRecord;

public class IndexRecordMerger
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(IndexRecordMerger));

    private readonly MunicipalitySearcher _municipalitySearcher;
    private readonly IndexRecordAbraxasMerger _indexRecordAbraxasMerger;
    private readonly IndexRecordBaumerMerger _indexRecordBaumerMerger;

    public IndexRecordMerger(
        MunicipalitySearcher municipalitySearcher,
        IndexRecordAbraxasMerger indexRecordAbraxasMerger,
        IndexRecordBaumerMerger indexRecordBaumerMerger)
    {
        _municipalitySearcher = municipalitySearcher;
        _indexRecordAbraxasMerger = indexRecordAbraxasMerger;
        _indexRecordBaumerMerger = indexRecordBaumerMerger;
    }

    public void Merge(
        VotingCardLayout votingCard,
        Generated.IndexRecordXml.IndexRecord indexRecord,
        Dictionary<string, Municipality> municipalities)
    {
        if (indexRecord == null)
        {
            votingCard.FirstPageIndexRecordAbraxas = string.Empty;
            votingCard.RemainingPagesIndexRecordAbraxas = string.Empty;

            votingCard.FirstPageIndexRecordBaumer = string.Empty;
            votingCard.RemainingPagesIndexRecordBaumer = string.Empty;

            return;
        }

        for (int nbIndex = 0; nbIndex < indexRecord.Items.Length; nbIndex++)
        {
            object item = indexRecord.Items[nbIndex];

            if (item.GetType() == typeof(IndexRecordAbraxas))
            {
                MergeAbraxas(
                    votingCard,
                    (IndexRecordAbraxas)item,
                    municipalities);
                continue;
            }

            if (item.GetType() == typeof(IndexRecordBaumer))
            {
                var indexRecordBaumer = (IndexRecordBaumer)item;

                _indexRecordBaumerMerger.Merge(
                    votingCard,
                    indexRecordBaumer);
            }
        }
    }

    private void MergeAbraxas(
        VotingCardLayout votingCard,
        IndexRecordAbraxas indexRecordAbraxas,
        Dictionary<string, Municipality> municipalities)
    {
        var municipality = _municipalitySearcher.GetMunicipality(municipalities, votingCard);

        if (municipality == null)
        {
            Logger.Error(Error.IndexRecordMergerGetMunicipalityNonexistentKey, "Key [{0}]", votingCard.MunicipalityId);
            return;
        }

        _indexRecordAbraxasMerger.Merge(votingCard,
            indexRecordAbraxas,
            municipality);
    }
}
