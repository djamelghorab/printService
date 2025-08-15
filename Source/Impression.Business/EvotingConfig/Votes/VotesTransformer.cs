// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Contest;
using Impression.Business.EvotingPrint;
using Impression.Contract;
using Impression.Enums;
using Impression.Generated.EvotingConfig.V70;
using System.Collections.Generic;
using System.Linq;

namespace Impression.Business.EvotingConfig.Votes;

public class VotesTransformer
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(VotesTransformer));

    public VoteBo[] Transform(
        string contestIdentification,
        voteInformationType[] voteInformationTypes)
    {
        if (voteInformationTypes == null)
        {
            return [];
        }
        var votes = new List<VoteBo>();

        foreach (var vote in voteInformationTypes.Select(voteInfoType => voteInfoType.vote))
        {
            var voteDescription = VoteDescription(vote.voteDescription);
            var questions = Questions(contestIdentification, vote);

            if (!int.TryParse(vote.votePosition, out int votePosition))
            {
                Logger.Error(
                    Error.VotesTransformerObjectsVotePositionInvalid,
                    "Fail to parse vote position : [{0}]",
                    vote.votePosition);
            }


            votes.Add(new VoteBo
            {
                VoteIdentification = vote.voteIdentification,
                VotePosition = votePosition,
                DomainOfInfluence = vote.domainOfInfluence,
                VoteDescription = voteDescription,
                Questions = questions
            });
        }

        return votes.ToArray();
    }

    private QuestionBo[] Questions(
        string contestIdentification,
        voteType vote)
    {
        var questions = new List<QuestionBo>();

        foreach (var ballot in vote.ballot)
        {
            var question = Ballot(
                contestIdentification,
                vote.voteIdentification,
                ballot);
            questions.AddRange(question);
        }

        return questions.ToArray();
    }

    private QuestionBo[] Ballot(
        string contestIdentification,
        string voteIdentification,
        ballotType ballot)
    {
        if (!int.TryParse(ballot.ballotPosition, out int ballotPosition))
        {
            Logger.Error(
                Error.VotesTransformerObjectsBallotPositionInvalid,
                "Fail to parse ballot id : [{0}]",
                ballot.ballotIdentification);
        }

        var questions = new List<QuestionBo>();

        if (ballot.Item.GetType().Equals(typeof(standardBallotType)))
        {
            var standardQuestion = StandardBallot(
                contestIdentification,
                voteIdentification,
                (standardBallotType)ballot.Item,
                ballotPosition);
            questions.Add(standardQuestion);
        }

        if (ballot.Item.GetType().Equals(typeof(variantBallotType)))
        {
            var variantQuestion = VariantBallot(
                contestIdentification,
                voteIdentification,
                (variantBallotType)ballot.Item,
                ballotPosition);
            questions.AddRange(variantQuestion);
        }

        return questions.ToArray();
    }

    private QuestionBo StandardBallot(
        string contestIdentification,
        string voteIdentification,
        standardBallotType standardBallotType,
        int ballotPosition)
    {
        var ballotQuestion = BallotQuestion(standardBallotType.ballotQuestion);
        var ballotQuestionTitle = BallotQuestionTitle(standardBallotType.ballotQuestion);
        var complexity = Complexity(standardBallotType.answerType);
        var answers = Answers(contestIdentification, voteIdentification, standardBallotType.questionIdentification, standardBallotType.answer);

        var question = new QuestionBo
        {
            Complexity = complexity,
            BallotQuestion = ballotQuestion,
            BallotQuestionTitle = ballotQuestionTitle,
            Position = ballotPosition,
            Number = standardBallotType.questionNumber,
            Answers = answers,
            IsTieBreakQuestion = false,
        };

        return question;
    }

    private AnswerBo[] Answers(
        string contestIdentification,
        string voteIdentification,
        string questionIdentification,
        standardAnswerType[] standardAnswerTypes)
    {
        CheckNumberOfAnswers(standardAnswerTypes.Length, questionIdentification);

        var answers = new List<AnswerBo>();

        foreach (var standardAnswerType in standardAnswerTypes)
        {
            var answer = Answer(contestIdentification, voteIdentification, questionIdentification, standardAnswerType.answerIdentification, standardAnswerType.answerInfo);
            if (answer != null)
            {
                answers.Add(answer);
            }
        }

        return answers.ToArray();
    }

    private AnswerBo[] Answers(
        string contestIdentification,
        string voteIdentification,
        string questionIdentification,
        tiebreakAnswerType[] tiebreakAnswerTypes)
    {
        CheckNumberOfAnswers(tiebreakAnswerTypes.Length, questionIdentification);

        var answers = new List<AnswerBo>();

        foreach (var tiebreakAnswerType in tiebreakAnswerTypes)
        {
            var answer = Answer(contestIdentification, voteIdentification, questionIdentification, tiebreakAnswerType.answerIdentification, tiebreakAnswerType.answerInfo);
            if (answer != null)
            {
                answers.Add(answer);
            }
        }

        return answers.ToArray();
    }

    private void CheckNumberOfAnswers(int number, string questionIdentification)
    {
        if (number != 3)
        {
            Logger.Warning(
                Warning.VotesTransformerIncorrectNumberOfAnswers,
                "Votation question should have 3 answers for questionIdentification [{0}]",
                questionIdentification);
        }
    }

    private AnswerBo Answer(
        string contestIdentification,
        string voteIdentification,
        string questionIdentification,
        string answerIdentification,
        answerInformationType[] answerInformationTypes)
    {
        string codeIndexKey = CodeIndexKey.CreateAnswerCodeIdentifierKey(
                contestIdentification,
                voteIdentification,
                questionIdentification,
                answerIdentification);

        var answer = new AnswerBo
        {
            CodeIdentifierKey = codeIndexKey,
            AnswerLabel = answerInformationTypes.Select(answerInfo => new LabelLanguageValueBo
            {
                Language = answerInfo.language.ToString(),
                Value = answerInfo.answer
            }).ToArray(),
        };

        return answer;
    }

    /// <summary>
    /// Definition:
    /// The response type defines the allowed answers to a question submitted to the vote.
    /// Either one of the predefined values (1 – 4) or a text field with the allowed values
    /// in the relevant language is provided.
    /// 1 = yes / no
    /// 2 = yes / no / blank
    /// 3 = checked / blank
    /// 4 = Initiative / counter-proposal
    /// 5 = Initiative / counter-suggestion
    /// 6 = Object / popular proposal
    /// 7 = Main item / subsidiary proposal
    /// 
    /// Only types 2 and 4 are considered
    /// </summary>
    private Complexity Complexity(standardBallotTypeAnswerType standardBallotTypeAnswerType)
    {
        return standardBallotTypeAnswerType == standardBallotTypeAnswerType.Item4
            ? Bo.EvotingConfig.Contest.Complexity.Complex
            : Bo.EvotingConfig.Contest.Complexity.Simple;
    }

    private Complexity Complexity(standardQuestionTypeAnswerType standardQuestionTypeAnswerType)
    {
        return standardQuestionTypeAnswerType == standardQuestionTypeAnswerType.Item4
            ? Bo.EvotingConfig.Contest.Complexity.Complex
            : Bo.EvotingConfig.Contest.Complexity.Simple;
    }

    private Complexity Complexity(tieBreakQuestionTypeAnswerType tiebreakQuestionTypeAnswerType)
    {
        return tiebreakQuestionTypeAnswerType == tieBreakQuestionTypeAnswerType.Item4
            ? Bo.EvotingConfig.Contest.Complexity.Complex
            : Bo.EvotingConfig.Contest.Complexity.Simple;
    }

    private LabelLanguageValueBo[] BallotQuestionTitle(
        ballotQuestionTypeBallotQuestionInfo[] ballotQuestionTypeBallotQuestionInfoArray)
    {
        var labelsLanguageValue = new List<LabelLanguageValueBo>();

        if (ballotQuestionTypeBallotQuestionInfoArray == null)
        {
            return labelsLanguageValue.ToArray();
        }

        foreach (var ballotQuestionTypeBallotQuestionInfo in ballotQuestionTypeBallotQuestionInfoArray)
        {
            if (!string.IsNullOrEmpty(ballotQuestionTypeBallotQuestionInfo.ballotQuestionTitle))
            {
                labelsLanguageValue.Add(new LabelLanguageValueBo
                {
                    Language = ballotQuestionTypeBallotQuestionInfo.language.ToString(),
                    Value = ballotQuestionTypeBallotQuestionInfo.ballotQuestionTitle
                });
            }
        }

        return labelsLanguageValue.ToArray();
    }

    private LabelLanguageValueBo[] BallotQuestion(
        ballotQuestionTypeBallotQuestionInfo[] ballotQuestionTypeBallotQuestionInfoArray)
    {
        var labelsLanguageValue = new List<LabelLanguageValueBo>();

        if (ballotQuestionTypeBallotQuestionInfoArray == null)
        {
            return labelsLanguageValue.ToArray();
        }

        foreach (var ballotQuestionTypeBallotQuestionInfo in ballotQuestionTypeBallotQuestionInfoArray)
        {
            if (!string.IsNullOrEmpty(ballotQuestionTypeBallotQuestionInfo.ballotQuestion))
            {
                labelsLanguageValue.Add(new LabelLanguageValueBo
                {
                    Language = ballotQuestionTypeBallotQuestionInfo.language.ToString(),
                    Value = ballotQuestionTypeBallotQuestionInfo.ballotQuestion
                });
            }
        }

        return labelsLanguageValue.ToArray();
    }

    private LabelLanguageValueBo[] VoteDescription(
        voteDescriptionInformationTypeVoteDescriptionInfo[] voteDescriptionInformationTypeVoteDescriptionInfoArray)
    {
        var labelsLanguageValue = new List<LabelLanguageValueBo>();

        if (voteDescriptionInformationTypeVoteDescriptionInfoArray == null)
        {
            return labelsLanguageValue.ToArray();
        }

        foreach (var voteDescriptionInformationTypeVoteDescriptionInfo in voteDescriptionInformationTypeVoteDescriptionInfoArray)
        {
            if (!string.IsNullOrEmpty(voteDescriptionInformationTypeVoteDescriptionInfo.voteDescription))
            {
                labelsLanguageValue.Add(new LabelLanguageValueBo
                {
                    Language = voteDescriptionInformationTypeVoteDescriptionInfo.language.ToString(),
                    Value = voteDescriptionInformationTypeVoteDescriptionInfo.voteDescription
                });
            }
        }

        return labelsLanguageValue.ToArray();
    }

    /// VariantBallots contain a standardized structure:
    /// 1a simple question
    /// 1b simple question
    /// 1c complex question
    private QuestionBo[] VariantBallot(
        string contestIdentification,
        string voteIdentification,
        variantBallotType variantBallotType,
        int ballotPosition)
    {
        if (variantBallotType == null)
        {
            return [];
        }

        var questions = new List<QuestionBo>();

        var standardQuestionTypes = variantBallotType.standardQuestion;
        Ensure.IsNotNull(standardQuestionTypes, Error.VotesTransformerObjectsVariantBallotQuestionNull);
        Ensure.IsTrue(standardQuestionTypes.Length == 2, Error.VotesTransformerObjectsVariantBallotInvalidQuestion);

        var questions1 = VariantBallotObjet(contestIdentification, voteIdentification, standardQuestionTypes[0], ballotPosition);
        questions.Add(questions1);

        var questions2 = VariantBallotObjet(contestIdentification, voteIdentification, standardQuestionTypes[1], ballotPosition);
        questions.Add(questions2);

        var tiebreakQuestionTypes = variantBallotType.tieBreakQuestion[0];

        var tiebreakQuestion = VariantBallotTiebreakQuestion(contestIdentification, voteIdentification, tiebreakQuestionTypes, ballotPosition);
        questions.Add(tiebreakQuestion);

        return questions.ToArray();
    }

    private QuestionBo VariantBallotObjet(
        string contestIdentification,
        string voteIdentification,
        standardQuestionType standardQuestionType,
        int ballotPosition)
    {
        var ballotQuestion = BallotQuestion(standardQuestionType.ballotQuestion);
        var ballotQuestionTitle = BallotQuestionTitle(standardQuestionType.ballotQuestion);
        var complexity = Complexity(standardQuestionType.answerType);
        var answers = Answers(contestIdentification, voteIdentification, standardQuestionType.questionIdentification, standardQuestionType.answer);

        var question = new QuestionBo
        {
            Complexity = complexity,
            BallotQuestion = ballotQuestion,
            BallotQuestionTitle = ballotQuestionTitle,
            Position = ballotPosition,
            Number = standardQuestionType.questionNumber,
            Answers = answers,
            IsTieBreakQuestion = false,
        };

        return question;
    }

    private QuestionBo VariantBallotTiebreakQuestion(
        string contestIdentification,
        string voteIdentification,
        tieBreakQuestionType tiebreakQuestionType,
        int ballotPosition)
    {
        var ballotQuestion = BallotQuestion(tiebreakQuestionType.ballotQuestion);
        var ballotQuestionTitle = BallotQuestionTitle(tiebreakQuestionType.ballotQuestion);
        var complexity = Complexity(tiebreakQuestionType.answerType);
        var answers = Answers(contestIdentification, voteIdentification, tiebreakQuestionType.questionIdentification, tiebreakQuestionType.answer);

        var question = new QuestionBo
        {
            Complexity = complexity,
            BallotQuestion = ballotQuestion,
            BallotQuestionTitle = ballotQuestionTitle,
            Position = ballotPosition,
            Number = tiebreakQuestionType.questionNumber,
            Answers = answers,
            IsTieBreakQuestion = true,
        };

        return question;
    }
}
