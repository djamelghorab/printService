using Impression.Bo.EvotingPrint;
using Impression.Contract;
using Impression.Enums;
using Impression.Generated.EvotingPrint.V13;
using System.Collections.Generic;

namespace Impression.Business.EvotingPrint;

public class EvotingPrintTransformer
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(EvotingPrintTransformer));

    public EvotingPrintBo Transform(votingCardList votingCardList)
    {
        Ensure.IsNotNull(votingCardList, ErrorEnum.EvotingPrintTransformerTransformVotingCardListNull);
        Ensure.IsNotNull(votingCardList.contest, ErrorEnum.EvotingPrintTransformerTransformVotingCardListContestNull);
        Ensure.IsNotNull(votingCardList.contest.contestIdentification,
            ErrorEnum.EvotingPrintTransformerTransformVotingCardListContestContestIdentificationNull);

        Logger.Debug("Transform [votingCardList: {0}]", votingCardList.contest.contestIdentification);

        var contestIdentification = votingCardList.contest.contestIdentification;
        var votingCards = votingCardList.contest.votingCard;

        return new EvotingPrintBo
        {
            VotingCards = VotingCards(votingCards, contestIdentification)
        };
    }

    private List<VotingCardBo> VotingCards(
        votingCardType[] votingCards,
        string contestIdentification)
    {
        var voters = new List<VotingCardBo>();

        if (votingCards != null)
        {
            foreach (var votingCard in votingCards)
            {
                voters.Add(Voter(votingCard, contestIdentification));
            }
        }

        return voters;
    }

    private VotingCardBo Voter(votingCardType votingCard, string contestIdentification)
    {
        Ensure.IsNotNull(votingCard.voterIdentification, ErrorEnum.EvotingPrintTransformerTransformVotingCardVoterIdentificationNull);
        Ensure.IsNotNull(votingCard.votingCardId, ErrorEnum.EvotingPrintTransformerTransformVotingCardListContestVotingCardVotingCardIdNull);
        Ensure.IsNotNull(votingCard.startVotingKey, ErrorEnum.EvotingPrintTransformerTransformVotingCardListContestVotingCardStartVotingKeyNull);
        Ensure.IsNotNull(votingCard.ballotCastingKey, ErrorEnum.EvotingPrintTransformerTransformVotingCardListContestVotingCardBallotCastingKeyNull);
        Ensure.IsNotNull(votingCard.voteCastReturnCode, ErrorEnum.EvotingPrintTransformerTransformVotingCardListContestVotingCardVoteCastCodeNull);

        return new VotingCardBo
        {
            VoterIdentification = votingCard.voterIdentification,
            VotingCardId = votingCard.votingCardId,
            StartVotingKey = votingCard.startVotingKey,
            BallotCastingKey = votingCard.ballotCastingKey,
            VoteCastReturnCode = votingCard.voteCastReturnCode,
            CodeIdentifiers = Options(votingCard, contestIdentification),
        };
    }

    private List<CodeIdentifierBo> Options(
        votingCardType votingCard,
        string contestIdentification)
    {
        var optionIdentifiers = new List<CodeIdentifierBo>();

        if (votingCard.election != null)
        {
            foreach (var election in votingCard.election)
            {
                var optionElection = OptionsElection(contestIdentification, election);
                optionIdentifiers.AddRange(optionElection);

                if (election.writeInCandidate != null
                    && election.writeInCandidate.Length > 0)
                {
                    var optionWriteIns = OptionsWriteInsElection(contestIdentification, election);
                    optionIdentifiers.AddRange(optionWriteIns);
                }
            }
        }

        if (votingCard.vote != null)
        {
            foreach (var vote in votingCard.vote)
            {
                var constestOptions = OptionsVote(contestIdentification, vote);
                optionIdentifiers.AddRange(constestOptions);
            }
        }

        return optionIdentifiers;
    }

    private List<CodeIdentifierBo> OptionsWriteInsElection(
        string contestIdentification,
        electionType election)
    {
        var optionIdentifiers = new List<CodeIdentifierBo>();

        foreach (var writeInCandidate in election.writeInCandidate)
        {
            string key = CodeIndexKey.CreateWriteIns(
                contestIdentification,
                election.electionIdentification,
                writeInCandidate.writeInCandidateIdentification);

            var optionIdentifier = new CodeIdentifierBo
            {
                Key = key,
                ChoiceReturnCode = writeInCandidate.choiceReturnCode,
            };

            optionIdentifiers.Add(optionIdentifier);
        }

        return optionIdentifiers;
    }
    private List<CodeIdentifierBo> OptionsElection(
        string contestIdentification,
        electionType election)
    {
        if (election.candidate == null && election.list == null)
        {
            Logger.Error(ErrorEnum.EvotingPrintTransformerTransformVotingCardListContestVotingCardElectionListAndCandidateNull,
                "Election id : {0}", election.electionIdentification);
        }

        var optionIdentifiers = new List<CodeIdentifierBo>();

        if (election.candidate != null)
        {
            foreach (var candidate in election.candidate)
            {
                var option = OptionsElectionCandidate(contestIdentification, election, candidate);
                optionIdentifiers.AddRange(option);
            }
        }

        if (election.list != null)
        {
            foreach (var list in election.list)
            {
                var optionList = OptionsElectionList(contestIdentification, election, list);
                optionIdentifiers.Add(optionList);

                foreach (var candidate in list.candidate)
                {
                    var optionListCandidate = OptionsElectionListCandidate(contestIdentification, election, list, candidate);
                    optionIdentifiers.AddRange(optionListCandidate);
                }
            }
        }

        return optionIdentifiers;
    }

    private List<CodeIdentifierBo> OptionsElectionCandidate(
        string contestIdentification,
        electionType election,
        candidateType candidate)
    {
        Ensure.IsNotNull(candidate.choiceReturnCode, ErrorEnum.EvotingPrintTransformerTransformVotingCardListContestVotingCardElectionCandidateChoiceCodeNull);

        var optionIdentifiers = new List<CodeIdentifierBo>();
        int optionIndex = 0;

        foreach (string choiceReturnCode in candidate.choiceReturnCode)
        {
            optionIndex++;
            var option = OptionsElectionCandidateChoiceCode(contestIdentification, election, candidate, optionIndex, choiceReturnCode);
            optionIdentifiers.Add(option);
        }

        return optionIdentifiers;
    }

    private CodeIdentifierBo OptionsElectionCandidateChoiceCode(
        string contestIdentification,
        electionType election,
        candidateType candidate,
        int option,
        string choiceCode)
    {
        string key = CodeIndexKey.CreateCandidateCentered(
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

    private CodeIdentifierBo OptionsElectionList(
        string contestIdentification,
        electionType election,
        listType list)
    {
        string key = CodeIndexKey.CreateList(
            contestIdentification,
            election.electionIdentification,
            list.listIdentification);

        return new CodeIdentifierBo()
        {
            Key = key,
            ChoiceReturnCode = list.choiceReturnCode,
        };
    }

    private List<CodeIdentifierBo> OptionsElectionListCandidate(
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

            string key = CodeIndexKey.CreateCandidateList(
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

    private List<CodeIdentifierBo> OptionsVote(string contestIdentification, voteType vote)
    {
        Ensure.IsNotNull(vote.question, ErrorEnum.EvotingPrintTransformerTransformVotingCardListContestVotingCardVoteQuestionNull);

        var questions = new List<CodeIdentifierBo>();

        foreach (var question in vote.question)
        {
            var answers = OptionsVoteQuestion(contestIdentification, vote, question);
            questions.AddRange(answers);
        }

        return questions;
    }

    private List<CodeIdentifierBo> OptionsVoteQuestion(
        string contestIdentification,
        voteType vote,
        questionType question)
    {
        Ensure.IsNotNull(question.answer, ErrorEnum.EvotingPrintTransformerTransformVotingCardListContestVotingCardVoteQuestionAnswerNull);

        var answers = new List<CodeIdentifierBo>();

        foreach (var answer in question.answer)
        {
            var choiceCodes = OptionsVoteQuestionAnswer(contestIdentification, vote, question, answer);
            answers.Add(choiceCodes);
        }

        return answers;
    }

    private CodeIdentifierBo OptionsVoteQuestionAnswer(string contestIdentification,
                                                        voteType vote,
                                                        questionType question,
                                                        answerType answer)
    {
        string key = CodeIndexKey.Create(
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