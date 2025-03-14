// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Contest;
using Impression.Bo.EvotingConfig.Register;
using Impression.Bo.VotingCard;
using Impression.Business.EvotingConfig.NameLengthChecker;
using Impression.Business.EvotingConfig.OpeningHours;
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

    private readonly IDateTimeFormatter _dateTimeFormatter;
    private readonly ICandidateNameLengthChecker _candidateNameLengthChecker;

    public ContestMerger(
        IDateTimeFormatter dateTimeFormatter,
        ICandidateNameLengthChecker candidateNameLengthChecker)
    {
        _dateTimeFormatter = dateTimeFormatter;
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

        OpeningAndClosingHourBallotBox(votingCardLayout, contest);

        var questions = Questions(contest, votingCardLayout.DomainsOfInfluence);
        votingCardLayout.Votes = Votes(
            questions,
            votingCardLayout.DomainsOfInfluence);

        votingCardLayout.Elections = Elections(elections, votingCardLayout.DomainsOfInfluence);

        OnlyKeepOfficialMunicipalityLanguages(votingCardLayout);

        votingCardLayout.ContestOfFrDe = ContestOfFrDe(votingCardLayout.Votes, votingCardLayout.Elections);
    }

    internal void OpeningAndClosingHourBallotBox(VotingCardLayout votingCardLayout, ContestBo contest)
    {
        votingCardLayout.StartDateEvoteFr = string.Empty;
        votingCardLayout.StartDateEvoteDe = string.Empty;

        if (votingCardLayout.VoterAuthorization == null || contest.Authorizations == null)
        {
            return;
        }

        var authorizationMatchingVoter = Array.Find(
            contest.Authorizations,
            x => x.AuthorizationIdentification.Equals(
                votingCardLayout.VoterAuthorization,
                StringComparison.Ordinal));

        votingCardLayout.StartDateEvoteFr = _dateTimeFormatter.FormatFr(
            authorizationMatchingVoter.AuthorizationFromDate,
            authorizationMatchingVoter.AuthorizationToDate);
        votingCardLayout.StartDateEvoteDe = _dateTimeFormatter.FormatDe(
            authorizationMatchingVoter.AuthorizationFromDate,
            authorizationMatchingVoter.AuthorizationToDate);
    }

    /// <summary>
    /// Retourne la date au format "dd.MM.yyyy".
    /// cDate 01/01/2018 12:00 -> 01.01.2018
    /// </summary>
    /// <param name="contestDate"></param>
    /// <returns></returns>
    internal string Date_DD_MMMM_YYYY(DateTime contestDate)
    {
        return contestDate.ToString("dd.MM.yyyy");
    }

    /// <summary>
    /// Retourne la date au format "d. MMMM yyyy" avec une culture "de-DE".
    /// cDate 01/01/2018 12:00 -> 1. Januar 2018
    /// </summary>
    /// <param name="contestDate"></param>
    /// <returns></returns>
    internal string Date_DD_MMMM_YYYY_DE(DateTime contestDate)
    {
        var culture = CultureInfo.CreateSpecificCulture("de-DE");
        return contestDate.ToString("d. MMMM yyyy", culture);
    }

    private string ContestOfFrDe(List<Vote> votes, List<Election> elections)
    {
        string contestOfFrDe = "Scrutin du / Urnengang vom";
        string voteOfFrDe = "Votation du / Abstimmung vom";
        string electionOfFrDe = "Election du / Wahl vom";

        bool hasVotes = votes != null && votes.Count != 0;
        bool hasElections = elections != null && elections.Count != 0;

        if (hasVotes && !hasElections)
        {
            return voteOfFrDe;
        }
        else if (hasElections && !hasVotes)
        {
            return electionOfFrDe;
        }
        else
        {
            return contestOfFrDe;
        }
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
            // Code2OptionId = blankCandidatesEmptyList != null ? blankCandidatesEmptyList.OptionIdentifier : string.Empty,
            IndentureNumber = list.IndentureNumber,
            ListDescription = LanguageLabels(list.ListDescription),
            ListDescriptionShort = LanguageLabels(list.ListDescriptionShort),
            Candidates = Candidates(list.Candidates, election, blankCandidates),
            IsListEmpty = list.IsListEmpty
        };

        return result;
    }

    //20181017
    //Nous avions une propriété Tri de type int dans la classe Candidat.
    //Cette propriété était utilisé uniquement à cet endroit pour que les données 
    //de sorties soient dans le même ordre que les données d'entrées.
    //En effet, le multithreading pouvait modifier cet ordre.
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

        // Si la liste des candidats blancs est trop petite, le programme génère une erreur volontairement et s'arrête. 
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
                    // Dans le cas de 1 candidats présent plusieurs fois dans une liste, il est possible 
                    // que nous arrivions dans ce cas borderline. Ne rien faire avec ce candidat si il est
                    // complètement identique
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

    private List<QuestionBo> Questions(ContestBo contest, DomainOfInfluenceBo[] domainsOfInfluence)
    {
        if (contest.Questions == null)
        {
            return [];
        }
        if (domainsOfInfluence == null)
        {
            return [];
        }

        var result = new List<QuestionBo>();
        foreach (var question in contest.Questions)
        {
            foreach (var domainOfInfluence in domainsOfInfluence)
            {
                if (question.DomainOfInfluence == domainOfInfluence.Id)
                {
                    result.Add(question);
                }
            }
        }
        return result;
    }

    private List<Question> Questions(IEnumerable<QuestionBo> questions)
    {
        var result = from question in questions
                     select new Question
                     {
                         Number = question.Number,
                         Position = question.Position,
                         IsGrouped = false,
                         BallotQuestionFr = question.BallotQuestionFr,
                         BallotQuestion = LanguageLabels(question.BallotQuestion),
                         BallotQuestionTitle = LanguageLabels(question.BallotQuestionTitle),
                         YesIdentificationCode = OptionId(AnswerType.Yes, question.Answers),
                         NoIdentificationCode = OptionId(AnswerType.No, question.Answers),
                         BlankIdentificationCode = OptionId(AnswerType.Empty, question.Answers),
                         InitiativeIdentificationCode = OptionId(AnswerType.Initiative, question.Answers),
                         CounterProposalIdentificationCode = OptionId(AnswerType.CounterProposal, question.Answers),
                         Answers = question.Answers.Select(answer => new Answer
                         {
                             AnswerLabel = LanguageLabels(answer.AnswerLabel),
                             CodeOptionId = answer.CodeIdentifierKey
                         }).ToList(),
                         IsTieBreakQuestion = question.IsTieBreakQuestion,
                     };

        var questionsList = result.ToList();

        ApplyGroup(questionsList);

        return questionsList;
    }

    private List<Vote> Votes(
        IEnumerable<QuestionBo> questions,
        DomainOfInfluenceBo[] domainsOfInfluence)
    {
        var dictionary =
            new Dictionary<string, List<QuestionBo>>();

        var keys = questions.Select(question => question.DomainOfInfluence).Distinct();

        foreach (string key in keys)
        {
            dictionary.Add(key, []);
        }

        foreach (var question in questions)
        {
            dictionary[question.DomainOfInfluence].Add(question);
        }

        var votes = new List<Vote>();

        foreach (string key in keys)
        {
            var domainOfInfluence = DomainOfInfluence(key, domainsOfInfluence);
            var voteDescription = LanguageLabels(dictionary[key][0].VoteDescription);

            votes.Add(
                new Vote
                {
                    DomainOfInfluence = domainOfInfluence,
                    Identification = dictionary[key][0].VoteIdentification,
                    Description = voteDescription,
                    Questions = Questions(dictionary[key])
                }
            );
        }

        foreach (var vote in votes)
        {
            ApplyGroup(vote.Questions);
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

    /// <summary>
    /// 20160531
    /// Il convient de supprimer ou alléger les lignes qui séparent les 
    /// objets d'une même votation complexe 1a, 1b, 1c
    /// Pour ce faire, nous avons besoin de savoir que les objets appartiennent
    /// au même groupe et les objets du même groupe doivent se suivre.
    /// 
    /// Ainsi :
    /// 
    /// votation 1a
    /// votation 1b
    /// votation 1c
    /// votation 2
    /// votation 3
    /// 
    /// Sortira :
    /// 
    /// votation 1a  |  Grouped 
    /// votation 1b  |  Grouped 
    /// votation 1c  |
    /// votation 2   |
    /// votation 3   |
    /// 
    /// </summary>
    /// <param name="questions"></param>
    private void ApplyGroup(List<Question> questions)
    {
        Question previousQuestion = null;
        foreach (var question in questions)
        {
            if (previousQuestion == null)
            {
                previousQuestion = question;
                continue;
            }

            if (question == null)
            {
                continue;
            }

            if (question.Position == previousQuestion.Position)
            {
                previousQuestion.IsGrouped = true;
            }

            previousQuestion = question;
        }
    }

    private string OptionId(AnswerType AnswerType, AnswerBo[] answers)
    {
        foreach (var answer in answers)
        {
            if (answer.StandardAnswerType == AnswerType)
            {
                return answer.CodeIdentifierKey;
            }
        }
        return string.Empty;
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

        FilterLanguagesInVotes(votingCardLayout, languagesToShow);
        FilterLanguagesInElections(votingCardLayout, languagesToShow);
    }

    private void FilterLanguagesInVotes(VotingCardLayout votingCardLayout, IEnumerable<string> languagesToShow)
    {
        foreach (var vote in votingCardLayout.Votes)
        {
            if (vote.DomainOfInfluence == null
                || vote.DomainOfInfluence.Type == null
                || !vote.DomainOfInfluence.Type.Equals(DomainOfInfluenceType.Municipality, StringComparison.InvariantCultureIgnoreCase))
            {
                continue;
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
    }

    private void FilterLanguagesInElections(VotingCardLayout votingCardLayout, IEnumerable<string> languagesToShow)
    {
        foreach (var election in votingCardLayout.Elections)
        {
            if (election.DomainOfInfluence == null
                || election.DomainOfInfluence.Type == null
                || !election.DomainOfInfluence.Type.Equals(DomainOfInfluenceType.Municipality, StringComparison.InvariantCultureIgnoreCase))
            {
                continue;
            }

            FilterLanguageInLanguageLabels(election.ElectionDescription, languagesToShow);
            FilterLanguageInLanguageLabels(election.ElectionDescriptionShort, languagesToShow);

            FilterLanguagesInLists(languagesToShow, election);
        }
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
