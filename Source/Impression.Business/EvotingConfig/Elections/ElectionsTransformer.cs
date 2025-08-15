// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Contest;
using Impression.Business.EvotingPrint;
using Impression.Enums;
using Impression.Generated.EvotingConfig.V70;
using System.Collections.Generic;
using System.Linq;

namespace Impression.Business.EvotingConfig.Elections;

public class ElectionsTransformer
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ElectionsTransformer));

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
            CandidateAccumulation = GetCandidateAccumulation(electionInformation),
            ElectionGroupPosition = GetElectionGroupPosition(electionGroupBallot),
            NumberOfMandates = GetNumberOfMandates(electionInformation),
            ElectionDescription = ElectionDescription(electionInformation.election.electionDescription, DescriptionSize.Normal),
            ElectionDescriptionShort = ElectionDescription(electionInformation.election.electionDescription, DescriptionSize.Short)
        };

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

    private int GetNumberOfMandates(electionInformationType electionInformation)
    {
        bool numberOfMandatesParsed = int.TryParse(electionInformation.election.numberOfMandates, out int numberOfMandates);
        if (!numberOfMandatesParsed)
        {
            Logger.Warning(Warning.ElectionDisTransformerElectionNumberOfMandateInvalid,
                "Election Identification : [{0}]", electionInformation.election.electionIdentification);
        }
        return numberOfMandates;
    }

    /// <summary>
    /// To determine the position of the lection in the layout
    /// If there is an error, the default value is 0.
    /// </summary>
    private int GetElectionGroupPosition(electionGroupBallotType electionGroupe)
    {
        bool electionGroupPositionParsed = int.TryParse(electionGroupe.electionGroupPosition, out int electionGroupPosition);
        if (!electionGroupPositionParsed)
        {
            Logger.Warning(Warning.ElectionDisTransformerElectionGroupPositionInvalid,
                "Election Groupe Position : [{0}]", electionGroupe.electionGroupPosition);
        }
        return electionGroupPosition;
    }

    /// <summary>
    /// To determine whether we are dealing with a listless election, you can:
    ///     - Rely on the presence of values under candidate (referenceOnPosition and position)
    ///     - Check that the list is empty
    /// Only the second approach is used, as the XSD does not allow validation of the first approach
    /// </summary>
    private CenteredType GetCenteredType(electionInformationType electionInformation)
    {
        var result = electionInformation.list == null || electionInformation.list.Length == 0 ? CenteredType.CandidateCentered : CenteredType.PartyCentered;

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
            var emptyCandidatesGroupToAdd = CandidatesGroupPartyCenteredEmptyList(contestIdentification, electionInformation, electionInformation.emptyList);

            if (emptyCandidatesGroupToAdd != null)
            {
                candidatesGroups.Add(emptyCandidatesGroupToAdd);
            }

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
            var emptyListCandidates = new ElectoralListBo
            {
                IsListEmpty = true,
                Candidates = [],
            };
            candidatesGroups.Add(emptyListCandidates);
            Logger.Error(Error.ElectionDisTransformerCreateWriteInsEmptyListCandidatesNotExists,
                "ElectionId: [{0}]", electionInformation.election.electionIdentification);
        }

        var emptyListsCandidates = candidatesGroups.First(l => l.IsListEmpty);
        AddWriteInsToList(contestIdentification, electionInformation, emptyListsCandidates);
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

        list.IsListEmpty = false;

        return list;
    }

    private ElectoralListBo CandidatesGroupPartyCenteredEmptyList(string contestIdentification, electionInformationType electionInformation, emptyListType emptyListType)
    {
        var emptyList = new ElectoralListBo
        {
            HasOrderOfPrecedence = true
        };

        bool success = int.TryParse(emptyListType.listOrderOfPrecedence, out int orderOfPrecedence);

        if (success)
        {
            emptyList.OrderOfPrecedence = orderOfPrecedence;
        }
        else
        {
            emptyList.OrderOfPrecedence = 0;
            emptyList.HasOrderOfPrecedence = false;
            Logger.Warning(Warning.ElectionDisTransformerListListOrderOfPrecedenceConversionFailed,
                "EmptyList Identification : [{0}] Cannot convert to int <listOderOfPrecedence>",
                emptyListType.listIdentification);
        }

        emptyList.IndentureNumber = emptyListType.listIndentureNumber;

        emptyList.CodeIdentifierKey = OptionIdentifier(
            contestIdentification,
            electionInformation.election.electionIdentification,
            emptyListType.listIdentification);

        emptyList.ListDescription = ListDescription(emptyListType.listDescription, DescriptionSize.Normal);
        emptyList.ListDescriptionShort = ListDescription(emptyListType.listDescription, DescriptionSize.Short);

        var emptyPositionTypes = emptyListType.emptyPosition;

        emptyList.Candidates = CandidatesPartyCenteredEmptyList(
            contestIdentification,
            electionInformation.election.electionIdentification,
            emptyListType.listIdentification,
            emptyPositionTypes);

        emptyList.IsListEmpty = true;

        return emptyList;
    }

    private void AddWriteInsToList(string contestIdentification, electionInformationType electionInformation, ElectoralListBo candidatesGroup)
    {
        var emptyListCandidatesWriteIns = new List<CandidateBo>();
        emptyListCandidatesWriteIns.AddRange(candidatesGroup.Candidates);

        foreach (var writeInPosition in electionInformation.writeInPosition)
        {
            string codeIndexKey = CodeIndexKey.CreateWriteInsCodeIdentifierKey(
                contestIdentification,
                electionInformation.election.electionIdentification,
                writeInPosition.writeInPositionIdentification);

            var writeIns = new CandidateBo
            {
                FamilyName = string.Empty,
                CallName = string.Empty,
                ReferenceOnPosition = string.Empty,
                CodeIdentifierKey = codeIndexKey,
                CandidateType = CandidateType.WriteIns,
                WriteInsText = MapPositionText(writeInPosition.returnCodeWriteInDescriptionInfo),
            };

            emptyListCandidatesWriteIns.Add(writeIns);
        }

        candidatesGroup.Candidates = emptyListCandidatesWriteIns.ToArray();
    }

    private ElectoralListBo CandidatesGroupCandidateCentered(string contestIdentification, electionInformationType electionInformation)
    {
        var candidatesGroup = new ElectoralListBo();

        var emptyListType = electionInformation.emptyList;

        var candidates = CandidatesCandidateCenteredEmptyList(contestIdentification, electionInformation, emptyListType);

        candidatesGroup.HasOrderOfPrecedence = true;
        bool success = int.TryParse(emptyListType.listOrderOfPrecedence, out int orderOfPrecedence);

        if (success)
        {
            candidatesGroup.OrderOfPrecedence = orderOfPrecedence;
        }
        else
        {
            candidatesGroup.OrderOfPrecedence = 0;
            candidatesGroup.HasOrderOfPrecedence = false;
            Logger.Warning(Warning.ElectionDisTransformerListListOrderOfPrecedenceConversionFailed,
                "List Identification : [{0}] Cannot convert to int <listOrderOfPrecedence>",
                emptyListType.listIdentification);
        }

        candidatesGroup.IndentureNumber = emptyListType.listIndentureNumber;

        candidatesGroup.CodeIdentifierKey = string.Empty;

        candidatesGroup.ListDescription = ListDescription(emptyListType.listDescription, DescriptionSize.Normal);
        candidatesGroup.ListDescriptionShort = ListDescription(emptyListType.listDescription, DescriptionSize.Short);

        candidatesGroup.Candidates = candidates;

        return candidatesGroup;
    }

    private CandidateBo[] CandidatesCandidateCenteredEmptyList(string contestIdentification, electionInformationType electionInformation, emptyListType emptyList)
    {
        var candidates = new List<CandidateBo>();

        // Named candidates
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

        // Empty candidates
        foreach (var emptyPosition in emptyList.emptyPosition)
        {
            var candidateToAdd = CandidateCandidateCenteredEmptyList(
                contestIdentification,
                electionInformation.election.electionIdentification,
                emptyList,
                emptyPosition);

            candidates.Add(candidateToAdd);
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

    private CandidateBo[] CandidatesPartyCenteredEmptyList(
                            string contestIdentification,
                            string electionidentification,
                            string emptyListIdentification,
                            emptyPositionType[] emptyPositionTypes)
    {
        var candidates = new List<CandidateBo>();

        if (emptyPositionTypes != null)
        {
            foreach (var emptyPositionType in emptyPositionTypes)
            {
                var candidateToAdd = CandidatePartyCenteredEmptyList(
                    contestIdentification,
                    electionidentification,
                    emptyListIdentification,
                    emptyPositionType);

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
            Logger.Error(Error.ElectionsTransformerCandidatePartyCentered, $"The candidate identification has not been found [candidateIdentification: {candidatePositionType.candidateIdentification}]");
        }

        return candidate;
    }

    private CandidateBo CandidatePartyCenteredEmptyList(string contestIdentification,
                          string electionidentification,
                          string emptyListIdentification,
                          emptyPositionType emptyPositionType)
    {
        var candidate = new CandidateBo();

        string codeIndexKey = CodeIndexKey.CreatePartyCenteredEmptyCodeIdentifierKey(contestIdentification,
            electionidentification,
            emptyListIdentification,
            emptyPositionType.emptyPositionIdentification);

        candidate.CodeIdentifierKey = codeIndexKey;

        candidate.ReferenceOnPosition = string.Empty;
        candidate.FamilyName = string.Empty;
        candidate.CallName = string.Empty;
        candidate.CandidateText = MapPositionText(emptyPositionType.emptyPositionTextInfo);
        candidate.CandidateType = CandidateType.EmptyCandidate;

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

    private CandidateBo CandidateCandidateCenteredEmptyList(string contestIdentification,
          string electionidentification,
          emptyListType emptyListType,
          emptyPositionType emptyPositionType)
    {
        var candidate = new CandidateBo
        {
            ReferenceOnPosition = string.Empty,
            FamilyName = string.Empty,
            CallName = string.Empty,
            CandidateText = MapPositionText(emptyPositionType.emptyPositionTextInfo),
            CandidateType = CandidateType.EmptyCandidate
        };

        string codeIndexKey = CodeIndexKey.CreateCandidateCandidateCenteredEmptyListCodeIdentifierKey(contestIdentification,
            electionidentification,
            emptyListType.listIdentification,
            emptyPositionType.emptyPositionIdentification);

        candidate.CodeIdentifierKey = codeIndexKey;

        return candidate;
    }

    private LabelLanguageValueBo[] MapPositionText(positionTextInfoTypePositionText[] positionTextInfoArray)
    {
        var labelsLanguageValue = new List<LabelLanguageValueBo>();

        if (positionTextInfoArray == null)
        {
            return labelsLanguageValue.ToArray();
        }

        foreach (var positionTextInfo in positionTextInfoArray)
        {
            if (!string.IsNullOrEmpty(positionTextInfo.positionTextShort))
            {
                labelsLanguageValue.Add(new LabelLanguageValueBo
                {
                    Language = positionTextInfo.language.ToString(),
                    Value = positionTextInfo.positionTextShort
                });
            }
        }

        return labelsLanguageValue.ToArray();
    }
}
