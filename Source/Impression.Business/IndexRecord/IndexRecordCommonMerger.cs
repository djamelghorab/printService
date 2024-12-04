using Impression.Bo.CarteVote;
using Impression.Generated.IndexRecordXml;
using System.Collections.Generic;
using System.Linq;

namespace Impression.Business.IndexRecord;

public class IndexRecordCommonMerger
{
    internal string GetTypeMailValue(TypeMail typeMail,
            CarteVote carteVote)
    {
        string result = carteVote.PrioriteAller == PrioriteAllerEnum.A ? typeMail.PriorityAValue : typeMail.PriorityBValue;
        return result;
    }

    internal string GetAnnexesValue(Annexes annexes,
        CarteVote carteVote)
    {
        if (annexes == null)
        {
            return string.Empty;
        }

        var domainOfInfluenceIdList = GetDomainOfInfluenceIdList(carteVote);
        var annexesValueList = new List<string>();

        foreach (var annexe in annexes.Annex)
        {
            if (annexe.AlwaysAvailable)
            {
                annexesValueList.Add(annexe.Id);
                continue;
            }

            foreach (string alias in annexe.DomainOfInfluenceIds)
            {
                if (domainOfInfluenceIdList.Contains(alias))
                {
                    annexesValueList.Add(annexe.Id);
                    break;
                }
            }
        }

        string separator = string.IsNullOrEmpty(annexes.Separator) ? string.Empty : annexes.Separator;

        string annexeValue = string.Join(separator, annexesValueList);
        return annexeValue;
    }

    internal IEnumerable<string> GetDomainOfInfluenceIdList(CarteVote carteVote)
    {
        foreach (var domain in carteVote.DomaineDInfluence)
        {
            yield return domain.Id;
        }
    }
}
