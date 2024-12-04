using Impression.Bo.CarteVote;
using Impression.Business.Communes;
using Impression.Enums;
using Impression.Generated.CommunesXml;
using Impression.Generated.IndexRecordXml;
using System.Collections.Generic;

namespace Impression.Business.IndexRecord;

public class IndexRecordMerger
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(IndexRecordMerger));

    private readonly CommuneSearcher _communeSearcher;
    private readonly IndexRecordAbraxasMerger _indexRecordAbraxasMerger;
    private readonly IndexRecordBaumerMerger _indexRecordBaumerMerger;

    public IndexRecordMerger(CommuneSearcher communeSearcher,
        IndexRecordAbraxasMerger indexRecordAbraxasMerger,
        IndexRecordBaumerMerger indexRecordBaumerMerger)
    {
        _communeSearcher = communeSearcher;
        _indexRecordAbraxasMerger = indexRecordAbraxasMerger;
        _indexRecordBaumerMerger = indexRecordBaumerMerger;
    }

    public void Merge(CarteVote carteVote,
        Generated.IndexRecordXml.IndexRecord indexRecord,
        Dictionary<string, Commune> communes)
    {
        if (indexRecord == null)
        {
            carteVote.FirstPageIndexRecordAbraxas = string.Empty;
            carteVote.RemainingPagesIndexRecordAbraxas = string.Empty;

            carteVote.FirstPageIndexRecordBaumer = string.Empty;
            carteVote.RemainingPagesIndexRecordBaumer = string.Empty;

            return;
        }

        for (int nbIndex = 0; nbIndex < indexRecord.Items.Length; nbIndex++)
        {
            object item = indexRecord.Items[nbIndex];

            if (item.GetType() == typeof(IndexRecordAbraxas))
            {
                MergeAbraxas(carteVote,
                    (IndexRecordAbraxas)item,
                    communes);
                continue;
            }

            if (item.GetType() == typeof(IndexRecordBaumer))
            {
                var indexRecordBaumer = (IndexRecordBaumer)item;

                _indexRecordBaumerMerger.Merge(carteVote,
                    indexRecordBaumer);
            }
        }
    }

    private void MergeAbraxas(CarteVote carteVote,
        IndexRecordAbraxas indexRecordAbraxas,
        Dictionary<string, Commune> communes)
    {
        var commune = _communeSearcher.GetCommune(communes, carteVote);

        if (commune == null)
        {
            Logger.Error(ErrorEnum.IndexRecordMergerGetCommuneNonexistantKey, "Key [{0}]", carteVote.NoOfsCommune);
            return;
        }

        _indexRecordAbraxasMerger.Merge(carteVote,
            indexRecordAbraxas,
            commune);
    }
}
