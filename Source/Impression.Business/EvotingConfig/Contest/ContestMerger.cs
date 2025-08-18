// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Contest;
using Impression.Bo.EvotingConfig.Register;
using Impression.Bo.VotingCard;
using Impression.Bo.VotingCard.Interfaces;
using Impression.Business.EvotingConfig.NameLengthChecker;
using Impression.Business.EvotingPrint;
using Impression.Contract;
using Impression.Enums;
using Impression.Extensions;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CandidateType = Impression.Bo.VotingCard.CandidateType;
using CenteredType = Impression.Bo.VotingCard.CenteredType;
using TypeOfElection = Impression.Bo.VotingCard.TypeOfElection;

namespace Impression.Business.EvotingConfig.Contest;

public class ContestMerger
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ContestMerger));

    private readonly ICandidateNameLengthChecker _candidateNameLengthChecker;

    public ContestMerger(ICandidateNameLengthChecker candidateNameLengthChecker)
    {
        _candidateNameLengthChecker = candidateNameLengthChecker;
    }

    public void Merge(VotingCardLayout votingCardLayout, ContestBo contest)
    {
        var elections = new List<ElectionBo>();

        if (votingCardLayout.DomainsOfInfluence != null)
        {
            elections = Elections(contest, votingCardLayout.DomainsOfInfluence);
        }

        votingCardLayout.ContestDate_DD_MM_YYYY = Date_DD_MMMM_YYYY(contest.Date);
        votingCardLayout.ContestDate_DD_MMMM_YYYY_DE = Date_DD_MMMM_YYYY_DE(contest.Date);

        var votes = Votes(contest, votingCardLayout.DomainsOfInfluence);

        votingCardLayout.VoteElections = new List<IVoteElection>();
        votingCardLayout.VoteElections.AddRange(Votes(votes, votingCardLayout.DomainsOfInfluence));
        votingCardLayout.VoteElections.AddRange(Elections(elections, votingCardLayout.DomainsOfInfluence));
        votingCardLayout.VoteElections = votingCardLayout.VoteElections.OrderBy(sort => sort.Position).ToList();
        OnlyKeepOfficialMunicipalityLanguages(votingCardLayout);
    }

    internal string Date_DD_MMMM_YYYY(DateTime contestDate)
    {
        return contestDate.ToString("dd.MM.yyyy");
    }

    internal string Date_DD_MMMM_YYYY_DE(DateTime contestDate)
    {
        var culture = CultureInfo.CreateSpecificCulture("de-DE");
        return contestDate.ToString("d. MMMM yyyy", culture);
    }

    private ElectionBo ElectionInDomainOfInfluence(ElectionBo election, DomainOfInfluenceBo[] domainsOfInfluence)
    {
        if (election == null)
        {
            return null;
        }
        else
        {
            return InDomainOfInfluence(domainsOfInfluence, election.DomainOfInfluence) ? election : null;
        }
    }

    private bool InDomainOfInfluence(DomainOfInfluenceBo[] domainsOfInfluence, string domainOfInfluenceElection)
    {
        foreach (var domainOfInfluence in domainsOfInfluence)
        {
            if (domainOfInfluenceElection == domainOfInfluence.Id)
            {
                return true;
            }
        }
        return false;
    }

    private List<ElectionBo> Elections(ContestBo contest, DomainOfInfluenceBo[] domainsOfInfluence)
    {
        if (contest.Elections == null)
        {
            return [];
        }

        var elections = new List<ElectionBo>();

        foreach (var election in contest.Elections)
        {
            var electionTmp = ElectionInDomainOfInfluence(election, domainsOfInfluence);
            if (electionTmp != null)
            {
                elections.Add(electionTmp);
            }
        }

        return elections;
    }

    private List<Election> Elections(
        List<ElectionBo> electionsXml,
        DomainOfInfluenceBo[] domainsOfInfluence)
    {
        if (electionsXml == null
            || electionsXml.Count == 0)
        {
            return [];
        }

        var elections = new List<Election>();

        foreach (var electionXml in electionsXml)
        {
            var electionToAdd = Election(electionXml, domainsOfInfluence);

            if (electionToAdd != null)
            {
                elections.Add(electionToAdd);
            }
        }

        return elections;
    }

    private Election Election(
        ElectionBo electionXml,
        DomainOfInfluenceBo[] domainsOfInfluence)
    {
        if (electionXml == null)
        {
            return null;
        }

        var typeOfElection = TypeOfElection(electionXml);
        var centeredType = CenteredType(electionXml);
        ElectoralListBo blankCandidatesEmptyList = null;

        if (centeredType != Bo.VotingCard.CenteredType.CandidateCentered)
        {
            blankCandidatesEmptyList = BlankCandidatesEmptyList(electionXml);
        }

        var result = new Election
        {
            TypeOfElection = typeOfElection,
            CenteredType = centeredType,
            Accumulation = electionXml.CandidateAccumulation,
            ElectionIdentification = electionXml.ElectionIdentification,
            ElectionDescription = LanguageLabels(electionXml.ElectionDescription),
            ElectionDescriptionShort = LanguageLabels(electionXml.ElectionDescriptionShort),
            DomainOfInfluence = DomainOfInfluence(electionXml.DomainOfInfluence, domainsOfInfluence),
            Position = electionXml.ElectionGroupPosition,

            Lists = (from list in electionXml.Lists
                     select ElectoralList(list, electionXml, blankCandidatesEmptyList)).ToList()
        };

        return result;
    }

    private TypeOfElection TypeOfElection(ElectionBo electionXml)
    {
        bool success = Enum.TryParse<TypeOfElection>(electionXml.TypeOfElection.ToString(), false, out var result);
        if (!success || result == Bo.VotingCard.TypeOfElection.Unknown)
        {
            Logger.Error(Error.ContestMergerTypeOfElectionFailed,
                "Election id : [{0}]", electionXml.ElectionIdentification);
        }

        return result;
    }

    private CenteredType CenteredType(ElectionBo electionXml)
    {
        bool success = Enum.TryParse<CenteredType>(electionXml.CenteredType.ToString(), false, out var result);
        if (!success || result == Bo.VotingCard.CenteredType.Unknown)
        {
            Logger.Error(Error.ContestMergerCenteredTypeFailed,
                "Election id : [{0}]", electionXml.ElectionIdentification);
        }

        return result;
    }

    private ElectoralListBo BlankCandidatesEmptyList(ElectionBo election)
    {
        var lists = election.Lists;

        foreach (var list in lists)
        {
            if (list.IsListEmpty)
            {
                return list;
            }
        }

        Logger.Error(Error.ContestMergerBlankCandidatesEmptyListBlankCandidatesEmptyListNotFound, "Election id: [{0}]", election.ElectionIdentification);

        return null;
    }

    private ElectoralList ElectoralList(
        ElectoralListBo list,
        ElectionBo election,
        ElectoralListBo blankCandidatesEmptyList)
    {
        var blankCandidates = Array.Empty<CandidateBo>();
        if (blankCandidatesEmptyList != null)
        {
            blankCandidates = blankCandidatesEmptyList.Candidates;
        }

        var result = new ElectoralList
        {
            OrderOfPrecedence = list.OrderOfPrecedence,
            Code1OptionId = list.CodeIdentifierKey,
            IndentureNumber = list.IndentureNumber,
            ListDescription = LanguageLabels(list.ListDescription),
            ListDescriptionShort = LanguageLabels(list.ListDescriptionShort),
            Candidates = Candidates(list.Candidates, election, blankCandidates),
            IsListEmpty = list.IsListEmpty
        };

        return result;
    }

    // We had a property named Tri of type int in the Candidate class.
    // This property was used only in this specific place to ensure that the output data
    // remained in the same order as the input data.
    // Indeed, multithreading could alter that order.
    private List<Candidate> OrderAndConvert(List<Tuple<int, Candidate>> tuples)
    {
        var result = new List<Candidate>();

        tuples = tuples.OrderBy(x => x.Item1).ToList();

        tuples.ForEach(x =>
        {
            result.Add(x.Item2);
        });

        return result;
    }

    private List<Candidate> Candidates(
        CandidateBo[] candidatesBo,
        ElectionBo election,
        CandidateBo[] blankCandidates)
    {
        if (election.CandidateAccumulation != 1
            && election.CandidateAccumulation != 2
            && election.CandidateAccumulation != 3)
        {
            Logger.Error(Error.ContestMergerCandidatesDisInvalidAccumulation, "Merge [Election.Accumulation of Election id : {0}]", election.ElectionIdentification);
        }

        var candidatesToReturn = new ConcurrentDictionary<string, Tuple<int, Candidate>>();

        // If the list of blank candidates is too small, the program deliberately throws an error and stops.
        if (blankCandidates.Length < candidatesBo.Length
            && election.CenteredType != Bo.EvotingConfig.Contest.CenteredType.CandidateCentered)
        {
            Logger.Error(Error.ContestMergerListBlankCandidatesNotComplete,
                "blankCandidates.Length and candidates.Length of election id : [{0}]",
                election.ElectionIdentification);

            return OrderAndConvert(candidatesToReturn.Values.ToList());
        }

        int sort = 0;

        foreach (var candidateBo in candidatesBo)
        {
            string key = candidateBo.CandidateType != Bo.EvotingConfig.Contest.CandidateType.Candidate
                ? Guid.NewGuid().ToString()
                : candidateBo.ReferenceOnPosition;

            string referenceOnPosition = candidateBo.ReferenceOnPosition;

            string code1Key;
            string code2Key = string.Empty;
            string code3Key = string.Empty;

            if (candidateBo.CandidateType != Bo.EvotingConfig.Contest.CandidateType.WriteIns)
            {
                code1Key = CodeIndexKey.CreateCandidateCodeOptionId(candidateBo.CodeIdentifierKey, 1);
                code2Key = CodeIndexKey.CreateCandidateCodeOptionId(candidateBo.CodeIdentifierKey, 2);
                code3Key = CodeIndexKey.CreateCandidateCodeOptionId(candidateBo.CodeIdentifierKey, 3);
            }
            else
            {
                code1Key = candidateBo.CodeIdentifierKey;
            }

            string familyNameCallName = FamilyNameCallName(candidateBo);
            var candidateType = GetCandidateType(candidateBo);

            candidatesToReturn.AddOrUpdate(key,
                (_) => new Tuple<int, Candidate>(
                    sort,
                    new Candidate
                    {
                        CandidateType = candidateType,
                        ReferenceOnPosition = referenceOnPosition,
                        FamilyNameCallName = familyNameCallName,
                        CandidateText = LanguageLabels(candidateBo.CandidateText),
                        WriteInsText = LanguageLabels(candidateBo.WriteInsText),
                        Code1OptionId = code1Key,
                        Code2OptionId = code2Key,
                        Code3OptionId = code3Key,
                        Sort = (int)candidateType,
                    }
                ),
                (_, candidateTuple) =>
                {
                    // In the case where a single candidate appears multiple times in a list,
                    // we may encounter this borderline case. Do nothing with this candidate
                    // if they are completely identical.
                    var candidate = candidateTuple.Item2;

                    if (candidate.CandidateType.ToString() == candidateBo.CandidateType.ToString()
                        && candidate.ReferenceOnPosition == referenceOnPosition
                        && candidate.FamilyNameCallName == familyNameCallName
                        && candidate.Code1OptionId == code1Key
                        && candidate.Code2OptionId == code2Key
                        && candidate.Code3OptionId == code3Key)
                    {
                        return candidateTuple;
                    }

                    Logger.Error(Error.ContestMergerCandidatesDisInvalidCandidateDefinition,
                        "Merge [Candidate.OptionIdentifier of candidate id : {0}]", candidateBo.CodeIdentifierKey);

                    return candidateTuple;
                }
            );

            sort++;
        }

        return OrderAndConvert(candidatesToReturn.Values.ToList());
    }

    internal string FamilyNameCallName(CandidateBo candidate)
    {
        string result = string.Empty;

        if (candidate.CandidateType == Bo.EvotingConfig.Contest.CandidateType.EmptyCandidate)
        {
            return result;
        }

        if (candidate.CandidateType == Bo.EvotingConfig.Contest.CandidateType.WriteIns)
        {
            return result;
        }

        result = string.Format("{0} {1}", candidate.FamilyName, candidate.CallName);
        _candidateNameLengthChecker.IsCandidateNameTooLong(candidate.CodeIdentifierKey, result);

        return result;
    }

    internal CandidateType GetCandidateType(CandidateBo candidate)
    {
        if (candidate.CandidateType == Bo.EvotingConfig.Contest.CandidateType.Unknown)
        {
            Logger.Warning(Warning.ContestMergerCandidateTypeUnknown,
                "Candidate Id : [{0}]", candidate.CodeIdentifierKey);
        }

        string sCandidatType = candidate.CandidateType.ToString();

        bool success = Enum.TryParse<CandidateType>(sCandidatType, false, out var result);

        Ensure.IsTrue(success, Error.ContestMergerCandidateTypeTryParseFailed);

        return result;
    }

    private List<Question> Questions(IEnumerable<QuestionBo> questions)
    {
        var result = from question in questions
                     select new Question
                     {
                         Number = question.Number,
                         Position = question.Position,
                         BallotQuestion = LanguageLabels(question.BallotQuestion),
                         BallotQuestionTitle = LanguageLabels(question.BallotQuestionTitle),
                         Answers = question.Answers.Select(answer => new Answer
                         {
                             AnswerLabel = LanguageLabels(answer.AnswerLabel),
                             CodeOptionId = answer.CodeIdentifierKey
                         }).ToList(),
                         IsTieBreakQuestion = question.IsTieBreakQuestion,
                     };

        return result.ToList();
    }

    private List<VoteBo> Votes(ContestBo contest, DomainOfInfluenceBo[] domainsOfInfluence)
    {
        if (contest.Votes == null)
        {
            return [];
        }
        if (domainsOfInfluence == null)
        {
            return [];
        }

        var result = new List<VoteBo>();
        foreach (var vote in contest.Votes)
        {
            foreach (var domainOfInfluence in domainsOfInfluence)
            {
                if (vote.DomainOfInfluence == domainOfInfluence.Id)
                {
                    result.Add(vote);
                }
            }
        }
        return result;
    }

    private List<Vote> Votes(
        IEnumerable<VoteBo> voteBos,
        DomainOfInfluenceBo[] domainsOfInfluence)
    {
        var votes = new List<Vote>();

        foreach (var voteBo in voteBos)
        {
            var domainOfInfluence = DomainOfInfluence(voteBo.DomainOfInfluence, domainsOfInfluence);
            var voteDescription = LanguageLabels(voteBo.VoteDescription);

            votes.Add(
                new Vote
                {
                    Position = voteBo.VotePosition,
                    DomainOfInfluence = domainOfInfluence,
                    Identification = voteBo.VoteIdentification,
                    Description = voteDescription,
                    Questions = Questions(voteBo.Questions)
                }
            );
        }

        return votes;
    }

    private DomainOfInfluenceBo DomainOfInfluence(
        string domainOfInfluenceId,
        DomainOfInfluenceBo[] domainsOfInfluence)
    {
        foreach (var domainOfInfluence in domainsOfInfluence)
        {
            if (domainOfInfluence.Id == domainOfInfluenceId)
            {
                return domainOfInfluence;
            }
        }

        Logger.Error(Error.ContestMergerDomainOfInfluenceNotFound, "Domain of influence ID : {0}", domainOfInfluenceId);

        return new DomainOfInfluenceBo();
    }

    internal LanguageLabels LanguageLabels(LabelLanguageValueBo[] labelLanguageValues)
    {
        var result = new LanguageLabels();

        if (labelLanguageValues == null)
        {
            result.LanguageValuesDictionary = [];
            return result;
        }

        result.LanguageValuesDictionary = labelLanguageValues.ToDictionary(label => label.Language.ToLower(),
                                                       label => label.Value);
        return result;
    }

    /// <summary>
    /// For municipal votes and elections, only show labels (questions, description, ...)
    /// in the official language(s) of the municipality.
    /// This is useful when municipalities don't translate labels in every languages.
    /// </summary>
    internal void OnlyKeepOfficialMunicipalityLanguages(VotingCardLayout votingCardLayout)
    {
        if (votingCardLayout.MunicipalityLanguages == null
            || votingCardLayout.MunicipalityLanguages.Length == 0)
        {
            return;
        }

        var languagesToShow = votingCardLayout.MunicipalityLanguages.Select(l => l.ToIsoString());

        foreach (var voteElection in votingCardLayout.VoteElections)
        {
            switch (voteElection)
            {
                case Vote v:
                    FilterLanguagesInVotes(v, languagesToShow);
                    break;
                case Election e:
                    FilterLanguagesInElections(e, languagesToShow);
                    break;
                default:
                    break;
            }
        }
    }

    private void FilterLanguagesInVotes(Vote vote, IEnumerable<string> languagesToShow)
    {
        if (vote.DomainOfInfluence == null
            || vote.DomainOfInfluence.Type == null
            || !vote.DomainOfInfluence.Type.Equals(DomainOfInfluenceType.Municipality, StringComparison.InvariantCultureIgnoreCase))
        {
            return;
        }

        FilterLanguageInLanguageLabels(vote.Description, languagesToShow);

        foreach (var question in vote.Questions)
        {
            FilterLanguageInLanguageLabels(question.BallotQuestion, languagesToShow);
            FilterLanguageInLanguageLabels(question.BallotQuestionTitle, languagesToShow);

            foreach (var answer in question.Answers)
            {
                FilterLanguageInLanguageLabels(answer.AnswerLabel, languagesToShow);
            }
        }
    }

    private void FilterLanguagesInElections(Election election, IEnumerable<string> languagesToShow)
    {
        if (election.DomainOfInfluence == null
            || election.DomainOfInfluence.Type == null
            || !election.DomainOfInfluence.Type.Equals(DomainOfInfluenceType.Municipality, StringComparison.InvariantCultureIgnoreCase))
        {
            return;
        }

        FilterLanguageInLanguageLabels(election.ElectionDescription, languagesToShow);
        FilterLanguageInLanguageLabels(election.ElectionDescriptionShort, languagesToShow);

        FilterLanguagesInLists(languagesToShow, election);
    }

    private void FilterLanguagesInLists(IEnumerable<string> languagesToShow, Election election)
    {
        foreach (var list in election.Lists)
        {
            FilterLanguageInLanguageLabels(list.ListDescription, languagesToShow);
            FilterLanguageInLanguageLabels(list.ListDescriptionShort, languagesToShow);

            foreach (var candidate in list.Candidates)
            {
                if (candidate.CandidateType == CandidateType.EmptyCandidate)
                {
                    FilterLanguageInLanguageLabels(candidate.CandidateText, languagesToShow);
                }

                if (candidate.CandidateType == CandidateType.WriteIns)
                {
                    FilterLanguageInLanguageLabels(candidate.WriteInsText, languagesToShow);
                }
            }
        }
    }

    private void FilterLanguageInLanguageLabels(LanguageLabels languageLabels, IEnumerable<string> languagesToShow)
    {
        if (languageLabels == null)
        {
            return;
        }

        var filterd = languageLabels.LanguageValuesDictionary
                .Where(x => languagesToShow.Contains(x.Key))
                .ToDictionary(y => y.Key, y => y.Value);

        languageLabels.LanguageValuesDictionary = filterd;
    }
}
