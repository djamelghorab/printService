// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingPrint;
using Impression.Contract;
using Impression.Enums;
using Impression.Generated.EvotingPrint.V20;
using System.Collections.Generic;

namespace Impression.Business.EvotingPrint;

public class EvotingPrintTransformer
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(EvotingPrintTransformer));

    public EvotingPrintBo Transform(votingCardList votingCardList)
    {
        Ensure.IsNotNull(votingCardList, Error.EvotingPrintTransformerTransformVotingCardListNull);
        Ensure.IsNotNull(votingCardList.contest, Error.EvotingPrintTransformerTransformVotingCardListContestNull);
        Ensure.IsNotNull(votingCardList.contest.contestIdentification,
            Error.EvotingPrintTransformerTransformVotingCardListContestContestIdentificationNull);

        Logger.Debug("Transform [votingCardList: {0}]", votingCardList.contest.contestIdentification);

        string contestIdentification = votingCardList.contest.contestIdentification;
        var votingCards = votingCardList.contest.votingCard;

        return new EvotingPrintBo
        {
            VotingCards = TransformVotingCards(votingCards, contestIdentification)
        };
    }

    private List<VotingCardCodeBo> TransformVotingCards(
        votingCardType[] votingCards,
        string contestIdentification)
    {
        var voters = new List<VotingCardCodeBo>();

        if (votingCards != null)
        {
            foreach (var votingCard in votingCards)
            {
                voters.Add(TransformVoter(votingCard, contestIdentification));
            }
        }

        return voters;
    }

    private VotingCardCodeBo TransformVoter(
        votingCardType votingCard,
        string contestIdentification)
    {
        Ensure.IsNotNull(votingCard.voterIdentification, Error.EvotingPrintTransformerTransformVotingCardVoterIdentificationNull);
        Ensure.IsNotNull(votingCard.votingCardId, Error.EvotingPrintTransformerTransformVotingCardListContestVotingCardVotingCardIdNull);
        Ensure.IsNotNull(votingCard.startVotingKey, Error.EvotingPrintTransformerTransformVotingCardListContestVotingCardStartVotingKeyNull);
        Ensure.IsNotNull(votingCard.ballotCastingKey, Error.EvotingPrintTransformerTransformVotingCardListContestVotingCardBallotCastingKeyNull);
        Ensure.IsNotNull(votingCard.voteCastReturnCode, Error.EvotingPrintTransformerTransformVotingCardListContestVotingCardVoteCastCodeNull);

        return new VotingCardCodeBo
        {
            VoterIdentification = votingCard.voterIdentification,
            VotingCardId = votingCard.votingCardId,
            StartVotingKey = votingCard.startVotingKey,
            BallotCastingKey = votingCard.ballotCastingKey,
            VoteCastReturnCode = votingCard.voteCastReturnCode,
            CodeIdentifiers = CreateCodeIdentifiers(votingCard, contestIdentification),
        };
    }

    private List<CodeIdentifierBo> CreateCodeIdentifiers(
        votingCardType votingCard,
        string contestIdentification)
    {
        var optionIdentifiers = new List<CodeIdentifierBo>();

        if (votingCard.election != null)
        {
            foreach (var election in votingCard.election)
            {
                var optionElection = CreateOptionElection(contestIdentification, election);
                optionIdentifiers.AddRange(optionElection);

                if (election.writeInPosition != null
                    && election.writeInPosition.Length > 0)
                {
                    var optionWriteIns = CreateOptionWriteInsElection(contestIdentification, election);
                    optionIdentifiers.AddRange(optionWriteIns);
                }
            }
        }

        if (votingCard.vote != null)
        {
            foreach (var vote in votingCard.vote)
            {
                var contestOptions = CreateOptionVote(contestIdentification, vote);
                optionIdentifiers.AddRange(contestOptions);
            }
        }

        return optionIdentifiers;
    }

    private List<CodeIdentifierBo> CreateOptionWriteInsElection(
        string contestIdentification,
        electionType election)
    {
        var optionIdentifiers = new List<CodeIdentifierBo>();

        foreach (var writeInPosition in election.writeInPosition)
        {
            string key = CodeIndexKey.CreateWriteInsCodeIdentifierKey(
                contestIdentification,
                election.electionIdentification,
                writeInPosition.writeInPositionIdentification);

            var optionIdentifier = new CodeIdentifierBo
            {
                Key = key,
                ChoiceReturnCode = writeInPosition.choiceReturnCode,
            };

            optionIdentifiers.Add(optionIdentifier);
        }

        return optionIdentifiers;
    }
    private List<CodeIdentifierBo> CreateOptionElection(
        string contestIdentification,
        electionType election)
    {
        if (election.candidate == null && election.list == null)
        {
            Logger.Error(Error.EvotingPrintTransformerTransformVotingCardListContestVotingCardElectionListAndCandidateNull,
                "Election id : {0}", election.electionIdentification);
        }

        var optionIdentifiers = new List<CodeIdentifierBo>();

        if (election.candidate != null)
        {
            foreach (var candidate in election.candidate)
            {
                var option = CreateOptionElectionCandidate(contestIdentification, election, candidate);
                optionIdentifiers.AddRange(option);
            }
        }

        if (election.list != null)
        {
            foreach (var list in election.list)
            {
                var optionList = CreateOptionElectionList(contestIdentification, election, list);
                optionIdentifiers.Add(optionList);

                foreach (var candidate in list.candidate)
                {
                    var optionListCandidate = CreateOptionElectionListCandidate(contestIdentification, election, list, candidate);
                    optionIdentifiers.AddRange(optionListCandidate);
                }
            }
        }

        if (election.emptyList != null)
        {
            var optionList = CreateOptionElectionEmptyList(contestIdentification, election);
            optionIdentifiers.Add(optionList);

            foreach (var emptyPosition in election.emptyList.emptyPosition)
            {
                var optionEmptyListEmptyPosition = CreateOptionElectionEmptyListEmptyPosition(contestIdentification, election, emptyPosition);
                optionIdentifiers.AddRange(optionEmptyListEmptyPosition);
            }
        }

        return optionIdentifiers;
    }

    private List<CodeIdentifierBo> CreateOptionElectionCandidate(
        string contestIdentification,
        electionType election,
        candidateType candidate)
    {
        Ensure.IsNotNull(candidate.choiceReturnCode, Error.EvotingPrintTransformerTransformVotingCardListContestVotingCardElectionCandidateChoiceCodeNull);

        var optionIdentifiers = new List<CodeIdentifierBo>();
        int optionIndex = 0;

        foreach (string choiceReturnCode in candidate.choiceReturnCode)
        {
            optionIndex++;
            var option = CreateOptionElectionCandidateCodes(contestIdentification, election, candidate, optionIndex, choiceReturnCode);
            optionIdentifiers.Add(option);
        }

        return optionIdentifiers;
    }

    private CodeIdentifierBo CreateOptionElectionCandidateCodes(
        string contestIdentification,
        electionType election,
        candidateType candidate,
        int option,
        string choiceCode)
    {
        string key = CodeIndexKey.CreateCandidateCenteredCodeIdentifierKey(
            contestIdentification,
            election.electionIdentification,
            candidate.candidateIdentification,
            option);

        return new CodeIdentifierBo()
        {
            Key = key,
            ChoiceReturnCode = choiceCode,
        };
    }

    private CodeIdentifierBo CreateOptionElectionList(
        string contestIdentification,
        electionType election,
        listType list)
    {
        string key = CodeIndexKey.CreateListCodeIdentifierKey(
            contestIdentification,
            election.electionIdentification,
            list.listIdentification);

        return new CodeIdentifierBo()
        {
            Key = key,
            ChoiceReturnCode = list.choiceReturnCode,
        };
    }

    private CodeIdentifierBo CreateOptionElectionEmptyList(
    string contestIdentification,
    electionType election)
    {
        string key = CodeIndexKey.CreateListCodeIdentifierKey(
            contestIdentification,
            election.electionIdentification,
            election.emptyList.emptyListIdentification);

        return new CodeIdentifierBo()
        {
            Key = key,
            ChoiceReturnCode = election.emptyList.choiceReturnCode,
        };
    }

    private List<CodeIdentifierBo> CreateOptionElectionListCandidate(
        string contestIdentification,
        electionType election,
        listType list,
        candidateListType candidate)
    {
        var result = new List<CodeIdentifierBo>();
        int choiceReturnCodeIndex = 0;

        foreach (string choiceReturnCode in candidate.choiceReturnCode)
        {
            choiceReturnCodeIndex++;

            string key = CodeIndexKey.CreateCandidateCodeIdentifierKey(
                contestIdentification,
                election.electionIdentification,
                list.listIdentification,
                candidate.candidateListIdentification,
                choiceReturnCodeIndex);

            var optionIdentifier = new CodeIdentifierBo()
            {
                Key = key,
                ChoiceReturnCode = choiceReturnCode,
            };

            result.Add(optionIdentifier);
        }

        return result;
    }

    private List<CodeIdentifierBo> CreateOptionElectionEmptyListEmptyPosition(
    string contestIdentification,
    electionType election,
    emptyPositionType emptyPosition)
    {
        var result = new List<CodeIdentifierBo>();

        string key = CodeIndexKey.CreateCandidateCodeIdentifierKey(
            contestIdentification,
            election.electionIdentification,
            election.emptyList.emptyListIdentification,
            emptyPosition.emptyPositionIdentification,
            1);

        var optionIdentifier = new CodeIdentifierBo()
        {
            Key = key,
            ChoiceReturnCode = emptyPosition.choiceReturnCode,
        };

        result.Add(optionIdentifier);

        return result;
    }

    private List<CodeIdentifierBo> CreateOptionVote(string contestIdentification, voteType vote)
    {
        Ensure.IsNotNull(vote.question, Error.EvotingPrintTransformerTransformVotingCardListContestVotingCardVoteQuestionNull);

        var questions = new List<CodeIdentifierBo>();

        foreach (var question in vote.question)
        {
            var answers = CreateOptionVoteQuestion(contestIdentification, vote, question);
            questions.AddRange(answers);
        }

        return questions;
    }

    private List<CodeIdentifierBo> CreateOptionVoteQuestion(
        string contestIdentification,
        voteType vote,
        questionType question)
    {
        Ensure.IsNotNull(question.answer, Error.EvotingPrintTransformerTransformVotingCardListContestVotingCardVoteQuestionAnswerNull);

        var answers = new List<CodeIdentifierBo>();

        foreach (var answer in question.answer)
        {
            var choiceCodes = CreateOptionVoteQuestionAnswer(contestIdentification, vote, question, answer);
            answers.Add(choiceCodes);
        }

        return answers;
    }

    private CodeIdentifierBo CreateOptionVoteQuestionAnswer(string contestIdentification,
                                                        voteType vote,
                                                        questionType question,
                                                        answerType answer)
    {
        string key = CodeIndexKey.CreateAnswerCodeIdentifierKey(
            contestIdentification,
            vote.voteIdentification,
            question.questionIdentification,
            answer.answerIdentification);

        return new CodeIdentifierBo()
        {
            Key = key,
            ChoiceReturnCode = answer.choiceReturnCode,
        };
    }
}