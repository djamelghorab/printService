// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.VotingCard;
using Impression.Generated.IndexRecordXml;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Impression.Business.IndexRecord;

public class IndexRecordCommonMerger
{
    internal string GetPriorityTypeMailValue(
        TypeMail typeMail,
        VotingCardLayout votingCard)
    {
        string result = votingCard.OutgoingMailPriorityType == PriorityType.A ? typeMail.PriorityAValue : typeMail.PriorityBValue;
        return result;
    }

    internal string GetAnnexesValue(
        Annexes annexes,
        VotingCardLayout votingCard)
    {
        if (annexes == null)
        {
            return string.Empty;
        }

        var domainOfInfluenceIdList = GetDomainOfInfluenceIdList(votingCard);
        var annexesValueList = new List<string>();

        foreach (var annexe in annexes.Annex)
        {
            if (annexe.AlwaysAvailable)
            {
                annexesValueList.Add(annexe.Id);
                continue;
            }

            bool domainOfInfluenceMatch = Array.Exists(
                annexe.DomainOfInfluenceIds,
                x => domainOfInfluenceIdList.Contains(x));

            if (domainOfInfluenceMatch)
            {
                annexesValueList.Add(annexe.Id);
            }
        }

        string separator = string.IsNullOrEmpty(annexes.Separator) ? string.Empty : annexes.Separator;

        string annexeValue = string.Join(separator, annexesValueList);
        return annexeValue;
    }

    internal IEnumerable<string> GetDomainOfInfluenceIdList(VotingCardLayout votingCard)
    {
        foreach (var domain in votingCard.DomainsOfInfluence)
        {
            yield return domain.Id;
        }
    }
}
