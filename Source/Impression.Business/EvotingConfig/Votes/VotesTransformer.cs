// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Contest;
using Impression.Business.EvotingPrint;
using Impression.Contract;
using Impression.Enums;
using Impression.Generated.EvotingConfig.V60;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Impression.Business.EvotingConfig.Votes;

public class VotesTransformer
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(VotesTransformer));

    private readonly AnswersProvider _answersProvider;
    private readonly Canton _canton;

    public VotesTransformer(AnswersProvider answersProvider, Canton canton)
    {
        _answersProvider = answersProvider;
        _canton = canton;
    }

    public QuestionBo[] Transform(
        string contestIdentification,
        voteInformationType[] voteInformationTypes)
    {
        if (voteInformationTypes == null)
        {
            return [];
        }

        var questions = new List<QuestionBo>();

        foreach (var voteInformationType in voteInformationTypes)
        {
            var result = Questions(contestIdentification, voteInformationType);
            if (result != null)
            {
                questions.AddRange(result);
            }
        }

        return questions.ToArray();
    }

    private QuestionBo[] Questions(
        string contestIdentification,
        voteInformationType voteInformationType)
    {
        var questions = new List<QuestionBo>();

        var vote = voteInformationType.vote;
        string voteIdentification = vote.voteIdentification;

        var voteDescription = VoteDescription(vote.voteDescription);

        foreach (var ballot in vote.ballot)
        {
            var question = Ballot(
                contestIdentification,
                voteIdentification,
                ballot,
                vote.domainOfInfluence,
                voteDescription);
            questions.AddRange(question);
        }

        return questions.ToArray();
    }

    private QuestionBo[] Ballot(
        string contestIdentification,
        string voteIdentification,
        ballotType ballot,
        string domainOfInfluence,
        LabelLanguageValueBo[] voteDescriptionArray)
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
                domainOfInfluence,
                voteDescriptionArray,
                ballotPosition);
            questions.Add(standardQuestion);
        }

        if (ballot.Item.GetType().Equals(typeof(variantBallotType)))
        {
            var variantQuestion = VariantBallot(
                contestIdentification,
                voteIdentification,
                (variantBallotType)ballot.Item,
                domainOfInfluence,
                voteDescriptionArray,
                ballotPosition);
            questions.AddRange(variantQuestion);
        }

        return questions.ToArray();
    }

    private QuestionBo StandardBallot(
        string contestIdentification,
        string voteIdentification,
        standardBallotType standardBallotType,
        string domainOfInfluence,
        LabelLanguageValueBo[] voteDescriptionArray,
        int ballotPosition)
    {
        string labelFr = Label(standardBallotType.ballotQuestion, languageType.fr);
        Label(standardBallotType.ballotQuestion, languageType.de);
        LabelTitle(standardBallotType.ballotQuestion, languageType.fr);
        LabelTitle(standardBallotType.ballotQuestion, languageType.de);
        var ballotQuestion = BallotQuestion(standardBallotType.ballotQuestion);
        var ballotQuestionTitle = BallotQuestionTitle(standardBallotType.ballotQuestion);
        var complexity = Complexity(standardBallotType.answerType);
        var answers = Answers(contestIdentification, voteIdentification, standardBallotType.questionIdentification, standardBallotType.answer);

        var question = new QuestionBo
        {
            VoteIdentification = voteIdentification,
            Complexity = complexity,
            DomainOfInfluence = domainOfInfluence,
            VoteDescription = voteDescriptionArray,
            BallotQuestionFr = labelFr,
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
            StandardAnswerType = AnswerType(answerInformationTypes),
            AnswerLabel = answerInformationTypes.Select(answerInfo => new LabelLanguageValueBo
            {
                Language = answerInfo.language.ToString(),
                Value = answerInfo.answer
            }).ToArray(),
        };

        return answer;
    }

    private AnswerType AnswerType(answerInformationType[] translations)
    {
        if (_canton == Canton.GR || _canton == Canton.SwissPost)
        {
            // GR and SwissPost uses Answer tag to display votations labels
            // Soon this same behavior will be implemented for all cantons
            return Bo.EvotingConfig.Contest.AnswerType.Unknown;
        }

        var translationsList = new List<answerInformationType>(translations);
        translationsList.Sort(SortHelper.Compare);

        foreach (var translation in translationsList)
        {
            string answerInformationType = translation.answer.ToLower();
            if (_answersProvider.ContainsKey(answerInformationType))
            {
                return _answersProvider.Get(answerInformationType);
            }
        }

        var error = new StringBuilder();
        foreach (var translation in translationsList)
        {
            error.AppendFormat("{0};", translation.answer.ToLower());
        }
        Logger.Error(Error.VotesTransformerAnswerUnknownAnswer, "AcceptableAnswer: {0}", error);

        return Bo.EvotingConfig.Contest.AnswerType.Unknown;
    }

    /// <summary>
    /// Définition:
    /// Le type de réponse définit les réponses à une question soumise à la votation qui sont autorisées.
    /// Soit l’une des valeurs prédéfinies (1 – 4) soit un champ de texte avec les valeurs autorisées
    /// dans langue pertinente sont livrées.
    /// 1 = oui / non
    /// 2 = oui / non / vide
    /// 3 = coché / vide
    /// 4 = Initiative / contre-projet
    /// 5 = Initiative / contre-proposition
    /// 6 = Objet / proposition populaire
    /// 7 = Objet principal / proposition subsidiaire
    /// 
    /// 20160414
    /// On ne se préocupe que du type 2 et 4
    /// </summary>
    private Complexity Complexity(standardBallotTypeAnswerType standardBallotTypeAnswerType)
    {
        return standardBallotTypeAnswerType == standardBallotTypeAnswerType.Item4
            ? Bo.EvotingConfig.Contest.Complexity.Complex
            : Bo.EvotingConfig.Contest.Complexity.Simple;
    }

    /// <summary>
    /// Définition:
    /// Le type de réponse définit les réponses à une question soumise à la votation qui sont autorisées.
    /// Soit l’une des valeurs prédéfinies (1 – 4) soit un champ de texte avec les valeurs autorisées
    /// dans langue pertinente sont livrées.
    /// 1 = oui / non
    /// 2 = oui / non / vide
    /// 3 = coché / vide
    /// 4 = Initiative / contre-projet
    /// 5 = Initiative / contre-proposition
    /// 6 = Objet / proposition populaire
    /// 7 = Objet principal / proposition subsidiaire
    /// 
    /// 20160414
    /// On ne se préocupe que du type 2 et 4
    /// </summary>
    private Complexity Complexity(standardQuestionTypeAnswerType standardQuestionTypeAnswerType)
    {
        return standardQuestionTypeAnswerType == standardQuestionTypeAnswerType.Item4
            ? Bo.EvotingConfig.Contest.Complexity.Complex
            : Bo.EvotingConfig.Contest.Complexity.Simple;
    }

    /// <summary>
    /// Définition:
    /// Le type de réponse définit les réponses à une question soumise à la votation qui sont autorisées.
    /// Soit l’une des valeurs prédéfinies (1 – 4) soit un champ de texte avec les valeurs autorisées
    /// dans langue pertinente sont livrées.
    /// 1 = oui / non
    /// 2 = oui / non / vide
    /// 3 = coché / vide
    /// 4 = Initiative / contre-projet
    /// 5 = Initiative / contre-proposition
    /// 6 = Objet / proposition populaire
    /// 7 = Objet principal / proposition subsidiaire
    /// 
    /// 20160414
    /// On ne se préocupe que du type 2 et 4
    /// </summary>
    private Complexity Complexity(tieBreakQuestionTypeAnswerType tiebreakQuestionTypeAnswerType)
    {
        return tiebreakQuestionTypeAnswerType == tieBreakQuestionTypeAnswerType.Item4
            ? Bo.EvotingConfig.Contest.Complexity.Complex
            : Bo.EvotingConfig.Contest.Complexity.Simple;
    }

    private string Label(
        ballotQuestionTypeBallotQuestionInfo[] ballotQuestionTypeBallotQuestionInfoArray,
        languageType languageType)
    {
        string[] answers = ballotQuestionTypeBallotQuestionInfoArray
            .Where(b => b.language == languageType)
            .Select(b => b.ballotQuestion)
            .ToArray();

        string label = string.Join(Environment.NewLine, answers);

        return label;
    }

    internal string LabelTitle(
        ballotQuestionTypeBallotQuestionInfo[] ballotQuestionTypeBallotQuestionInfoArray,
        languageType languageType)
    {
        string[] answers = ballotQuestionTypeBallotQuestionInfoArray
            .Where(b => b.language == languageType)
            .Select(b => b.ballotQuestionTitle)
            .ToArray();

        string label = string.Join(Environment.NewLine, answers);

        return label;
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

    /// Les VariantBallot contiennent une structure standardisée :
    /// 1a question simple
    /// 1b question simple
    /// 1c question complexe
    private QuestionBo[] VariantBallot(
        string contestIdentification,
        string voteIdentification,
        variantBallotType variantBallotType,
        string domainOfInfluence,
        LabelLanguageValueBo[] voteDescriptionArray,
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

        var questions1 = VariantBallotObjet(contestIdentification, voteIdentification, standardQuestionTypes[0], domainOfInfluence, voteDescriptionArray, ballotPosition);
        questions.Add(questions1);

        var questions2 = VariantBallotObjet(contestIdentification, voteIdentification, standardQuestionTypes[1], domainOfInfluence, voteDescriptionArray, ballotPosition);
        questions.Add(questions2);

        var tiebreakQuestionTypes = variantBallotType.tieBreakQuestion[0];

        var tiebreakQuestion = VariantBallotTiebreakQuestion(contestIdentification, voteIdentification, tiebreakQuestionTypes, domainOfInfluence, voteDescriptionArray, ballotPosition);
        questions.Add(tiebreakQuestion);

        return questions.ToArray();
    }

    private QuestionBo VariantBallotObjet(
        string contestIdentification,
        string voteIdentification,
        standardQuestionType standardQuestionType,
        string domainOfInfluence,
        LabelLanguageValueBo[] voteDescriptionArray,
        int ballotPosition)
    {
        string ballotQuestionFr = Label(standardQuestionType.ballotQuestion, languageType.fr);
        Label(standardQuestionType.ballotQuestion, languageType.de);
        LabelTitle(standardQuestionType.ballotQuestion, languageType.fr);
        LabelTitle(standardQuestionType.ballotQuestion, languageType.de);
        var ballotQuestion = BallotQuestion(standardQuestionType.ballotQuestion);
        var ballotQuestionTitle = BallotQuestionTitle(standardQuestionType.ballotQuestion);
        var complexity = Complexity(standardQuestionType.answerType);
        var answers = Answers(contestIdentification, voteIdentification, standardQuestionType.questionIdentification, standardQuestionType.answer);

        var question = new QuestionBo
        {
            VoteIdentification = voteIdentification,
            Complexity = complexity,
            DomainOfInfluence = domainOfInfluence,
            VoteDescription = voteDescriptionArray,
            BallotQuestionFr = ballotQuestionFr,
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
        string domainOfInfluence,
        LabelLanguageValueBo[] voteDescriptionArray,
        int ballotPosition)
    {
        string ballotQuestionFr = Label(tiebreakQuestionType.ballotQuestion, languageType.fr);
        Label(tiebreakQuestionType.ballotQuestion, languageType.de);
        LabelTitle(tiebreakQuestionType.ballotQuestion, languageType.fr);
        LabelTitle(tiebreakQuestionType.ballotQuestion, languageType.de);
        var ballotQuestion = BallotQuestion(tiebreakQuestionType.ballotQuestion);
        var ballotQuestionTitle = BallotQuestionTitle(tiebreakQuestionType.ballotQuestion);
        var complexity = Complexity(tiebreakQuestionType.answerType);
        var answers = Answers(contestIdentification, voteIdentification, tiebreakQuestionType.questionIdentification, tiebreakQuestionType.answer);

        var question = new QuestionBo
        {
            VoteIdentification = voteIdentification,
            Complexity = complexity,
            DomainOfInfluence = domainOfInfluence,
            VoteDescription = voteDescriptionArray,
            BallotQuestionFr = ballotQuestionFr,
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
