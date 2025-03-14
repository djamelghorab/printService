// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Contest;
using Impression.Business.EvotingPrint;
using Impression.CantonConfiguration.Interfaces;
using Impression.Contract;
using Impression.Enums;
using Impression.Generated.EvotingConfig.V60;
using System.Collections.Generic;
using System.Linq;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace Impression.Business.EvotingConfig.Elections;

public class ElectionsTransformer
{
    private readonly IElectionsConfig _electionsConfig;

    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ElectionsTransformer));

    public ElectionsTransformer(IElectionsConfig electionsConfig)
    {
        _electionsConfig = electionsConfig;
    }

    public ElectionBo[] Transform(string contestIdentification, electionGroupBallotType[] electionGroupBallots)
    {
        if (electionGroupBallots == null)
        {
            return [];
        }

        var elections = new List<ElectionBo>();

        foreach (var electionGroupBallot in electionGroupBallots)
        {
            var result = ElectionGroupBallot(contestIdentification, electionGroupBallot);
            elections.AddRange(result);
        }

        return elections.ToArray();
    }

    private IEnumerable<ElectionBo> ElectionGroupBallot(string contestIdentification, electionGroupBallotType electionGroupBallot)
    {
        if (electionGroupBallot.electionInformation == null)
        {
            yield break;
        }

        foreach (var election in electionGroupBallot.electionInformation)
        {
            var result = Election(contestIdentification, electionGroupBallot, election);

            if (result != null)
            {
                yield return result;
            }
        }
    }

    private ElectionBo Election(string contestIdentification, electionGroupBallotType electionGroupBallot, electionInformationType electionInformation)
    {
        var election = new ElectionBo
        {
            CenteredType = GetCenteredType(electionInformation),
            TypeOfElection = GetTypeOfElection(electionInformation.election.typeOfElection),
            ElectionIdentification = electionInformation.election.electionIdentification,
            DomainOfInfluence = electionGroupBallot.domainOfInfluence,
            CandidateAccumulation = GetCandidateAccumulation(electionInformation)
        };

        bool numberOfMandatesParsed = int.TryParse(electionInformation.election.numberOfMandates, out int numberOfMandates);
        if (!numberOfMandatesParsed)
        {
            Logger.Warning(Warning.ElectionDisTransformerElectionNumberOfMandateInvalid,
                "Election Identification : [{0}]", electionInformation.election.electionIdentification);
        }
        election.NumberOfMandates = numberOfMandates;

        election.ElectionDescription = ElectionDescription(electionInformation.election.electionDescription, DescriptionSize.Normal);
        election.ElectionDescriptionShort = ElectionDescription(electionInformation.election.electionDescription, DescriptionSize.Short);

        election.Lists = CandidatesGroups(contestIdentification, electionInformation, election.CenteredType);

        return election;
    }

    private TypeOfElection GetTypeOfElection(electionTypeTypeOfElection typeOfElection)
    {
        var result = TypeOfElection.Unknown;

        switch (typeOfElection)
        {
            case electionTypeTypeOfElection.Item1:
                result = TypeOfElection.Proportional;
                break;
            case electionTypeTypeOfElection.Item2:
                result = TypeOfElection.Majority;
                break;
        }

        return result;
    }

    /// <summary>
    /// 20171016
    /// Pour savoir, si nous avons à faire avec une élection sans liste, vous pouvez :
    ///     - Vous baser sur la présence de valeurs sous candidate(referenceOnPosition et position)
    ///     - Voir qu’une seule liste est à disposition et que celle-ci est « listEmpty=True »
    ///     
    /// Seul la deuxième proposition est retenue dans la mesure où la XSD ne permet pas de valider la première proposition
    /// 
    /// </summary>
    /// <param name="electionInformation"></param>
    /// <returns></returns>
    private CenteredType GetCenteredType(electionInformationType electionInformation)
    {
        var result = CenteredType.Unknown;

        if (electionInformation.list == null
            || electionInformation.list.Length == 0)
        {
            Logger.Error(Error.ElectionDisTransformerGetCenteredTypeFailed,
                "Election Id : [{0}]", electionInformation.election.electionIdentification);
            return result;
        }

        int electionInformationListLength = electionInformation.list.Length;
        var firstElectionInformation = electionInformation.list[0];

        result = electionInformationListLength == 1 && firstElectionInformation.listEmpty ? CenteredType.CandidateCentered : CenteredType.PartyCentered;

        Logger.Info("Election type of Election Id : [{0}]",
            electionInformation.election.electionIdentification);

        return result;
    }

    private int GetCandidateAccumulation(electionInformationType electionInformation)
    {
        int candidateAccumulation = 1;

        switch (electionInformation.election.candidateAccumulation)
        {
            case electionTypeCandidateAccumulation.Item1:
                candidateAccumulation = 1;
                break;
            case electionTypeCandidateAccumulation.Item2:
                candidateAccumulation = 2;
                break;
            case electionTypeCandidateAccumulation.Item3:
                candidateAccumulation = 3;
                break;
        }

        return candidateAccumulation;
    }

    private LabelLanguageValueBo[] ElectionDescription(
        electionDescriptionInformationTypeElectionDescriptionInfo[] electionDescriptions,
        DescriptionSize descriptionSize)
    {
        var labelsLanguageValue = new List<LabelLanguageValueBo>();

        if (electionDescriptions == null)
        {
            return labelsLanguageValue.ToArray();
        }

        foreach (var electionDescription in electionDescriptions)
        {
            if (descriptionSize == DescriptionSize.Short && !string.IsNullOrEmpty(electionDescription.electionDescriptionShort))
            {
                labelsLanguageValue.Add(new LabelLanguageValueBo
                {
                    Language = electionDescription.language.ToString(),
                    Value = electionDescription.electionDescriptionShort
                });
            }
            else if (descriptionSize == DescriptionSize.Normal && !string.IsNullOrEmpty(electionDescription.electionDescription))
            {
                labelsLanguageValue.Add(new LabelLanguageValueBo
                {
                    Language = electionDescription.language.ToString(),
                    Value = electionDescription.electionDescription
                });
            }
        }

        return labelsLanguageValue.ToArray();
    }

    private ElectoralListBo[] CandidatesGroups(string contestIdentification,
        electionInformationType electionInformation,
        CenteredType centeredType)
    {
        Ensure.IsTrue(centeredType != CenteredType.Unknown, Error.ElectionDisTransformerListsCenteredTypeUnknown);

        var candidatesGroups = new List<ElectoralListBo>();

        if (centeredType == CenteredType.CandidateCentered)
        {
            var candidatesGroupToAdd = CandidatesGroupCandidateCentered(contestIdentification, electionInformation);
            if (candidatesGroupToAdd != null)
            {
                candidatesGroups.Add(candidatesGroupToAdd);
            }
        }

        if (centeredType == CenteredType.PartyCentered && electionInformation.list != null)
        {
            foreach (var listType in electionInformation.list)
            {
                var candidatesGroupToAdd = CandidatesGroupPartyCentered(contestIdentification, electionInformation, listType);
                if (candidatesGroupToAdd != null)
                {
                    candidatesGroups.Add(candidatesGroupToAdd);
                }
            }
        }

        WriteIns(contestIdentification, electionInformation, candidatesGroups, centeredType);

        return candidatesGroups.ToArray();
    }

    private void WriteIns(string contestIdentification,
        electionInformationType electionInformation,
        List<ElectoralListBo> candidatesGroups,
        CenteredType centeredType)
    {
        if (!electionInformation.election.writeInsAllowed)
        {
            return;
        }

        if (centeredType == CenteredType.CandidateCentered)
        {
            AddWriteInsToList(contestIdentification, electionInformation, candidatesGroups[0]);
            return;
        }

        if (!candidatesGroups.Exists(l => l.IsListEmpty))
        {
            var emptyListBlankCandidates = new ElectoralListBo
            {
                IsListEmpty = true,
                Candidates = [],
            };
            candidatesGroups.Add(emptyListBlankCandidates);
            Logger.Error(Error.ElectionDisTransformerCreateWriteInsEmptyListBlankCandidatesNotExists,
                "ElectionId: [{0}]", electionInformation.election.electionIdentification);
        }

        var emptyListsblankCandidates = candidatesGroups.First(l => l.IsListEmpty);
        AddWriteInsToList(contestIdentification, electionInformation, emptyListsblankCandidates);
    }

    private ElectoralListBo CandidatesGroupPartyCentered(string contestIdentification, electionInformationType electionInformation, listType listType)
    {
        var list = new ElectoralListBo
        {
            HasOrderOfPrecedence = true
        };

        bool success = int.TryParse(listType.listOrderOfPrecedence, out int orderOfPrecedence);

        if (success)
        {
            list.OrderOfPrecedence = orderOfPrecedence;
        }
        else
        {
            list.OrderOfPrecedence = 0;
            list.HasOrderOfPrecedence = false;
            Logger.Warning(Warning.ElectionDisTransformerListListOrderOfPrecedenceConversionFailed,
                "List Identification : [{0}] Cannot convert to int <listOderOfPrecedence>",
                listType.listIdentification);
        }

        list.IndentureNumber = listType.listIndentureNumber;

        list.CodeIdentifierKey = OptionIdentifier(
            contestIdentification,
            electionInformation.election.electionIdentification,
            listType.listIdentification);

        list.ListDescription = ListDescription(listType.listDescription, DescriptionSize.Normal);
        list.ListDescriptionShort = ListDescription(listType.listDescription, DescriptionSize.Short);

        var candidatePositionTypes = listType.candidatePosition;
        var candidateTypes = electionInformation.candidate;

        list.Candidates = CandidatesPartyCentered(
            contestIdentification,
            electionInformation.election.electionIdentification,
            listType.listIdentification,
            candidateTypes,
            candidatePositionTypes);

        //20171004
        // Auparavant, dans ECH0157, on devait trouver par nous même si on était face à une liste de candidat blanc.
        // Désormais, cette donnée est disponible directement.
        list.IsListEmpty = listType.listEmpty;

        return list;
    }

    private void AddWriteInsToList(string contestIdentification, electionInformationType electionInformation, ElectoralListBo candidatesGroup)
    {
        var emptyListBlankCandidatesWriteIns = new List<CandidateBo>();
        emptyListBlankCandidatesWriteIns.AddRange(candidatesGroup.Candidates);

        int i = 1;

        foreach (var writeInCandidate in electionInformation.writeInCandidate)
        {
            string codeIndexKey = CodeIndexKey.CreateWriteInsCodeIdentifierKey(
                contestIdentification,
                electionInformation.election.electionIdentification,
                writeInCandidate.writeInCandidateIdentification);

            var writeInsText = new List<LabelLanguageValueBo>();

            if (_electionsConfig.WriteInsTextDe != null)
            {
                writeInsText.Add(new LabelLanguageValueBo
                {
                    Language = "de",
                    Value = _electionsConfig.WriteInsTextDe.Replace("{0}", i.ToString())
                });
            }

            if (_electionsConfig.WriteInsTextFr != null)
            {
                writeInsText.Add(new LabelLanguageValueBo
                {
                    Language = "fr",
                    Value = _electionsConfig.WriteInsTextFr.Replace("{0}", i.ToString())
                });
            }

            if (_electionsConfig.WriteInsTextIt != null)
            {
                writeInsText.Add(new LabelLanguageValueBo
                {
                    Language = "it",
                    Value = _electionsConfig.WriteInsTextIt.Replace("{0}", i.ToString())
                });
            }

            if (_electionsConfig.WriteInsTextRm != null)
            {
                writeInsText.Add(new LabelLanguageValueBo
                {
                    Language = "rm",
                    Value = _electionsConfig.WriteInsTextRm.Replace("{0}", i.ToString())
                });
            }
            var writeIns = new CandidateBo
            {
                FamilyName = string.Empty,
                CallName = string.Empty,
                ReferenceOnPosition = string.Empty,
                CodeIdentifierKey = codeIndexKey,
                CandidateType = CandidateType.WriteIns,
                WriteInsText = writeInsText.ToArray(),
            };

            emptyListBlankCandidatesWriteIns.Add(writeIns);

            i++;
        }

        candidatesGroup.Candidates = emptyListBlankCandidatesWriteIns.ToArray();
    }

    private ElectoralListBo CandidatesGroupCandidateCentered(string contestIdentification, electionInformationType electionInformation)
    {
        var candidatesGroup = new ElectoralListBo();

        var listTypeBlankCandidate = electionInformation.list.FirstOrDefault();

        if (listTypeBlankCandidate == null)
        {
            return candidatesGroup;
        }

        var candidates = CandidatesCandidateCentered(contestIdentification, electionInformation, listTypeBlankCandidate);

        candidatesGroup.HasOrderOfPrecedence = true;
        bool success = int.TryParse(listTypeBlankCandidate.listOrderOfPrecedence, out int orderOfPrecedence);

        if (success)
        {
            candidatesGroup.OrderOfPrecedence = orderOfPrecedence;
        }
        else
        {
            candidatesGroup.OrderOfPrecedence = 0;
            candidatesGroup.HasOrderOfPrecedence = false;
            Logger.Warning(Warning.ElectionDisTransformerListListOrderOfPrecedenceConversionFailed,
                "List Identification : [{0}] Cannot convert to int <listOderOfPrecedence>",
                listTypeBlankCandidate.listIdentification);
        }

        candidatesGroup.IndentureNumber = listTypeBlankCandidate.listIndentureNumber;

        candidatesGroup.CodeIdentifierKey = string.Empty;

        candidatesGroup.ListDescription = ListDescription(listTypeBlankCandidate.listDescription, DescriptionSize.Normal);
        candidatesGroup.ListDescriptionShort = ListDescription(listTypeBlankCandidate.listDescription, DescriptionSize.Short);

        candidatesGroup.Candidates = candidates;

        return candidatesGroup;
    }

    private CandidateBo[] CandidatesCandidateCentered(string contestIdentification, electionInformationType electionInformation, listType listTypeBlankCandidate)
    {
        var candidates = new List<CandidateBo>();

        //Candidats libre

        if (electionInformation.candidate != null)
        {
            foreach (var candidateType in electionInformation.candidate)
            {
                var candidatToAdd = CandidateCandidateCentered(
                    contestIdentification,
                    electionInformation.election.electionIdentification,
                    candidateType);

                candidates.Add(candidatToAdd);
            }
        }

        //Candidats blanc

        if (listTypeBlankCandidate != null && listTypeBlankCandidate.listEmpty)
        {
            foreach (var blankCandidate in listTypeBlankCandidate.candidatePosition)
            {
                var candidateToAdd = BlankCandidateCandidateCentered(
                    contestIdentification,
                    electionInformation.election.electionIdentification,
                    listTypeBlankCandidate,
                    blankCandidate);

                candidates.Add(candidateToAdd);
            }
        }

        return candidates.ToArray();
    }

    private LabelLanguageValueBo[] ListDescription(
        listDescriptionInformationTypeListDescriptionInfo[] descriptionInfoArray,
        DescriptionSize descriptionSize)
    {
        var labelsLanguageValue = new List<LabelLanguageValueBo>();

        if (descriptionInfoArray == null)
        {
            return labelsLanguageValue.ToArray();
        }

        foreach (var descriptionInfo in descriptionInfoArray)
        {
            if (descriptionSize == DescriptionSize.Short && !string.IsNullOrEmpty(descriptionInfo.listDescriptionShort))
            {
                labelsLanguageValue.Add(new LabelLanguageValueBo
                {
                    Language = descriptionInfo.language.ToString(),
                    Value = descriptionInfo.listDescriptionShort
                });
            }
            else if (descriptionSize == DescriptionSize.Normal && !string.IsNullOrEmpty(descriptionInfo.listDescription))
            {
                labelsLanguageValue.Add(new LabelLanguageValueBo
                {
                    Language = descriptionInfo.language.ToString(),
                    Value = descriptionInfo.listDescription
                });
            }
        }

        return labelsLanguageValue.ToArray();
    }

    private string OptionIdentifier(string contestIdentification, string electionIdentification, string listIdentification)
    {
        if (string.IsNullOrEmpty(electionIdentification))
        {
            Logger.Error(Error.ElectionDisTransformerListElectionIdentificationNull,
                "contestIdentification: {0}", contestIdentification);
        }
        if (string.IsNullOrEmpty(listIdentification))
        {
            Logger.Error(Error.ElectionDisTransformerListListIdentificationNull,
                "contestIdentification: {0}", contestIdentification);
        }

        string key = CodeIndexKey.CreateListCodeIdentifierKey(
            contestIdentification,
            electionIdentification,
            listIdentification);

        return key;
    }

    private CandidateBo[] CandidatesPartyCentered(
                                string contestIdentification,
                                string electionidentification,
                                string listIdentification,
                                candidateType[] candidateTypes,
                                candidatePositionType[] candidatePositionTypes)
    {
        var candidates = new List<CandidateBo>();

        if (candidatePositionTypes != null)
        {
            foreach (var candidatePositionType in candidatePositionTypes)
            {
                var candidateToAdd = CandidatePartyCentered(
                    contestIdentification,
                    electionidentification,
                    listIdentification,
                    candidateTypes,
                    candidatePositionType);

                if (candidateToAdd != null)
                {
                    candidates.Add(candidateToAdd);
                }
            }
        }

        return candidates.ToArray();
    }

    private CandidateBo CandidatePartyCentered(string contestIdentification,
                              string electionidentification,
                              string listIdentification,
                              candidateType[] candidateTypes,
                              candidatePositionType candidatePositionType)
    {
        var candidate = new CandidateBo
        {
            ReferenceOnPosition = candidatePositionType.candidateReferenceOnPosition
        };

        string codeIndexKey = CodeIndexKey.CreatePartyCenteredCodeIdentifierKey(contestIdentification,
            electionidentification,
            listIdentification,
            candidatePositionType.candidateListIdentification);

        candidate.CodeIdentifierKey = codeIndexKey;

        bool candidateFind = false;

        if (candidateTypes != null)
        {
            foreach (var candidateType in candidateTypes)
            {
                if (candidatePositionType.candidateIdentification == candidateType.candidateIdentification)
                {
                    candidateFind = true;
                    candidate.FamilyName = candidateType.familyName;
                    candidate.CallName = candidateType.callName ?? candidateType.firstName;
                    candidate.CandidateType = CandidateType.Candidate;
                    break;
                }
            }
        }

        if (!candidateFind)
        {
            //Nous avons affaire à un candidat blanc dans ce cas.

            candidate.FamilyName = string.Empty;
            candidate.CallName = string.Empty;
            candidate.CandidateText = CandidateText(candidatePositionType.candidateTextOnPosition);
            candidate.CandidateType = CandidateType.EmptyCandidate;
        }

        return candidate;
    }

    private CandidateBo CandidateCandidateCentered(string contestIdentification,
        string electionIdentification,
        candidateType candidateType)
    {
        var candidate = new CandidateBo
        {
            ReferenceOnPosition = candidateType.referenceOnPosition,
            CallName = candidateType.callName ?? candidateType.firstName,
            FamilyName = candidateType.familyName,
            CandidateType = CandidateType.Candidate
        };

        string codeIndexKey = CodeIndexKey.CreateCandidateCenteredCodeIdentifierKey(contestIdentification,
            electionIdentification,
            candidateType.candidateIdentification);

        candidate.CodeIdentifierKey = codeIndexKey;

        return candidate;
    }

    private CandidateBo BlankCandidateCandidateCentered(string contestIdentification,
          string electionidentification,
          listType listType,
          candidatePositionType candidatePositionType)
    {
        var candidate = new CandidateBo
        {
            ReferenceOnPosition = candidatePositionType.candidateReferenceOnPosition,
            FamilyName = string.Empty,
            CallName = string.Empty,
            CandidateText = CandidateText(candidatePositionType.candidateTextOnPosition),
            CandidateType = CandidateType.EmptyCandidate
        };

        string codeIndexKey = CodeIndexKey.CreateBlankCandidateCandidateCenteredCodeIdentifierKey(contestIdentification,
            electionidentification,
            listType.listIdentification,
            candidatePositionType.candidateListIdentification);

        candidate.CodeIdentifierKey = codeIndexKey;

        return candidate;
    }

    private LabelLanguageValueBo[] CandidateText(candidateTextInformationTypeCandidateTextInfo[] candidateTextInfoArray)
    {
        var labelsLanguageValue = new List<LabelLanguageValueBo>();

        if (candidateTextInfoArray == null)
        {
            return labelsLanguageValue.ToArray();
        }

        foreach (var candidateTextInfo in candidateTextInfoArray)
        {
            if (!string.IsNullOrEmpty(candidateTextInfo.candidateText))
            {
                labelsLanguageValue.Add(new LabelLanguageValueBo
                {
                    Language = candidateTextInfo.language.ToString(),
                    Value = candidateTextInfo.candidateText
                });
            }
        }

        return labelsLanguageValue.ToArray();
    }
}
