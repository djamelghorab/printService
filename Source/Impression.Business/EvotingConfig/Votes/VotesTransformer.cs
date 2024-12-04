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

    private readonly ReponsesProvider _reponses;
    private readonly CantonEnum _canton;

    public VotesTransformer(ReponsesProvider reponses, CantonEnum canton)
    {
        _reponses = reponses;
        _canton = canton;
    }

    public VoteBo[] Transform(string contestIdentification, voteInformationType[] votesInformation)
    {
        if (votesInformation == null)
        {
            return null;
        }

        var objets = new List<VoteBo>();

        foreach (var voteInformation in votesInformation)
        {
            var result = Objets(contestIdentification, voteInformation);
            if (result != null)
            {
                objets.AddRange(result);
            }
        }

        return objets.ToArray();
    }

    private VoteBo[] Objets(string contestIdentification, voteInformationType voteInformation)
    {
        var objets = new List<VoteBo>();

        var vote = voteInformation.vote;
        string voteidentification = vote.voteIdentification;

        var voteDescription = VoteDescription(vote.voteDescription);

        foreach (var ballot in vote.ballot)
        {
            var result = Ballot(
                contestIdentification,
                voteidentification,
                ballot,
                vote.domainOfInfluence,
                voteDescription);
            objets.AddRange(result);
        }

        return objets.ToArray();
    }

    private VoteBo[] Ballot(
        string contestIdentification,
        string voteidentification,
        ballotType ballot,
        string domaineofinfluence,
        LabelLanguageValueBo[] voteDescription)
    {
        if (!int.TryParse(ballot.ballotPosition, out int ballotPosition))
        {
            Logger.Error(
                ErrorEnum.VotationGravityTransformerObjetsBallotPositionInvalid,
                "Fail to parse ballot id : [{0}]",
                ballot.ballotIdentification);
        }

        var objets = new List<VoteBo>();

        if (ballot.Item.GetType().Equals(typeof(standardBallotType)))
        {
            var result = StandardBallot(
                contestIdentification,
                voteidentification,
                (standardBallotType)ballot.Item,
                domaineofinfluence,
                voteDescription,
                ballotPosition);
            objets.Add(result);
        }

        if (ballot.Item.GetType().Equals(typeof(variantBallotType)))
        {
            var result = VariantBallot(
                contestIdentification,
                voteidentification,
                (variantBallotType)ballot.Item,
                domaineofinfluence,
                voteDescription,
                ballotPosition);
            objets.AddRange(result);
        }

        return objets.ToArray();
    }

    private VoteBo StandardBallot(string contestIdentification,
        string voteidentification,
        standardBallotType item,
        string domaineofinfluence,
        LabelLanguageValueBo[] voteDescription,
        int ballotPosition)
    {
        string libellefr = Libelle(item.ballotQuestion, languageType.fr);
        Libelle(item.ballotQuestion, languageType.de);
        LibelleTitre(item.ballotQuestion, languageType.fr);
        LibelleTitre(item.ballotQuestion, languageType.de);
        var ballotQuestion = BallotQuestion(item.ballotQuestion);
        var ballotQuestionTitle = BallotQuestionTitle(item.ballotQuestion);
        var complexite = Complexite(item.answerType);
        var reponses = Reponses(contestIdentification, voteidentification, item.questionIdentification, item.answer);

        var objet = new VoteBo
        {
            VoteIdentification = voteidentification,
            Complexite = complexite,
            ContestIdentifier = 0,
            DomaineDInfluence = domaineofinfluence,
            VoteDescription = voteDescription,
            Libelle = libellefr,
            BallotQuestion = ballotQuestion,
            BallotQuestionTitle = ballotQuestionTitle,
            NoCommune = 0,
            NoCommuneSpecified = false,
            NoObjet = ballotPosition,
            CodeObjet = item.questionNumber,
            Reponses = reponses,
            IsTieBreakQuestion = false,
        };

        return objet;
    }

    private AnswerBo[] Reponses(string contestIdentification, string voteidentification, string questionIdentification, standardAnswerType[] answers)
    {
        CheckNumberOfAnswers(answers.Length, questionIdentification);

        var options = new List<AnswerBo>();

        foreach (var answer in answers)
        {
            var option = Reponse(contestIdentification, voteidentification, questionIdentification, answer.answerIdentification, answer.answerInfo);
            if (option != null)
            {
                options.Add(option);
            }
        }

        return options.ToArray();
    }

    private AnswerBo[] Reponses(string contestIdentification, string voteidentification, string questionIdentification, tiebreakAnswerType[] answers)
    {
        CheckNumberOfAnswers(answers.Length, questionIdentification);

        var options = new List<AnswerBo>();

        foreach (var answer in answers)
        {
            var option = Reponse(contestIdentification, voteidentification, questionIdentification, answer.answerIdentification, answer.answerInfo);
            if (option != null)
            {
                options.Add(option);
            }
        }

        return options.ToArray();
    }

    private void CheckNumberOfAnswers(int number, string questionIdentification)
    {
        if (number != 3)
        {
            Logger.Warning(
                WarningEnum.VotationGravityTransformerIncorrectNumberOfAnswers,
                "Votation question should have 3 answers for questionIdentification [{0}]",
                questionIdentification);
        }
    }

    private AnswerBo Reponse(string contestIdentification,
        string voteidentification,
        string questionIdentification,
        string answerIdentification,
        answerInformationType[] answers)
    {
        string key = CodeIndexKey.Create(
                contestIdentification,
                voteidentification,
                questionIdentification,
                answerIdentification);

        var option = new AnswerBo
        {
            CodeIdentifierKey = key,
            Reponse = Reponse(answers),
            AnswerInfo = answers.Select(answerInfo => new LabelLanguageValueBo
            {
                Language = answerInfo.language.ToString(),
                Value = answerInfo.answer
            }).ToArray(),
        };

        return option;
    }

    private AnswerType Reponse(answerInformationType[] translations)
    {
        if (_canton == CantonEnum.Grisons)
        {
            // GR uses AnswerInfo tag to display votations labels
            // Soon this same behavior will be implemented for all cantons
            return AnswerType.Unknown;
        }

        var ltranslations = new List<answerInformationType>(translations);
        ltranslations.Sort(SortHelper.Compare);

        foreach (var t in ltranslations)
        {
            string key = t.answer.ToLower();
            if (_reponses.ContainsKey(key))
            {
                return _reponses.Get(key);
            }
        }

        var error = new StringBuilder();
        foreach (var t in ltranslations)
        {
            error.AppendFormat("{0};", t.answer.ToLower());
        }
        Logger.Error(ErrorEnum.VotationGravityTransformerReponseUnknownResponse, "AcceptableAnswer: {0}", error);

        return AnswerType.Unknown;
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
    private Complexity Complexite(standardBallotTypeAnswerType answertype)
    {
        return answertype == standardBallotTypeAnswerType.Item4
            ? Complexity.Complexe
            : Complexity.Simple;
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
    private Complexity Complexite(standardQuestionTypeAnswerType answertype)
    {
        return answertype == standardQuestionTypeAnswerType.Item4
            ? Complexity.Complexe
            : Complexity.Simple;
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
    private Complexity Complexite(tieBreakQuestionTypeAnswerType answertype)
    {
        return answertype == tieBreakQuestionTypeAnswerType.Item4
            ? Complexity.Complexe
            : Complexity.Simple;
    }

    private string Libelle(ballotQuestionTypeBallotQuestionInfo[] ballotQuestions, languageType language)
    {
        string[] answers = ballotQuestions
            .Where(i => i.language == language)
            .Select(i => i.ballotQuestion)
            .ToArray();

        string libelle = string.Join(Environment.NewLine, answers);

        return libelle;
    }

    internal string LibelleTitre(ballotQuestionTypeBallotQuestionInfo[] ballotQuestions, languageType language)
    {
        string[] answers = ballotQuestions
            .Where(i => i.language == language)
            .Select(i => i.ballotQuestionTitle)
            .ToArray();

        string libelle = string.Join(Environment.NewLine, answers);

        return libelle;
    }

    private LabelLanguageValueBo[] BallotQuestionTitle(ballotQuestionTypeBallotQuestionInfo[] ballotQuestions)
    {
        var result = new List<LabelLanguageValueBo>();

        if (ballotQuestions == null)
        {
            return result.ToArray();
        }

        foreach (var ballotQuestion in ballotQuestions)
        {
            if (!string.IsNullOrEmpty(ballotQuestion.ballotQuestionTitle))
            {
                result.Add(new LabelLanguageValueBo
                {
                    Language = ballotQuestion.language.ToString(),
                    Value = ballotQuestion.ballotQuestionTitle
                });
            }
        }

        return result.ToArray();
    }

    private LabelLanguageValueBo[] BallotQuestion(ballotQuestionTypeBallotQuestionInfo[] ballotQuestions)
    {
        var result = new List<LabelLanguageValueBo>();

        if (ballotQuestions == null)
        {
            return result.ToArray();
        }

        foreach (var ballotQuestion in ballotQuestions)
        {
            if (!string.IsNullOrEmpty(ballotQuestion.ballotQuestion))
            {
                result.Add(new LabelLanguageValueBo
                {
                    Language = ballotQuestion.language.ToString(),
                    Value = ballotQuestion.ballotQuestion
                });
            }
        }

        return result.ToArray();
    }

    private LabelLanguageValueBo[] VoteDescription(voteDescriptionInformationTypeVoteDescriptionInfo[] voteDescriptions)
    {
        var result = new List<LabelLanguageValueBo>();

        if (voteDescriptions == null)
        {
            return result.ToArray();
        }

        foreach (var voteDescription in voteDescriptions)
        {
            if (!string.IsNullOrEmpty(voteDescription.voteDescription))
            {
                result.Add(new LabelLanguageValueBo
                {
                    Language = voteDescription.language.ToString(),
                    Value = voteDescription.voteDescription
                });
            }
        }

        return result.ToArray();
    }

    /// Les VariantBallot contiennent une structure standardisée :
    /// 1a question simple
    /// 1b question simple
    /// 1c question complexe
    private VoteBo[] VariantBallot(string contestIdentification, string voteidentification,
        variantBallotType variantBallot, string domaineofinfluence, LabelLanguageValueBo[] voteDescription, int ballotPosition)
    {
        if (variantBallot == null)
        {
            return null;
        }

        var objets = new List<VoteBo>();

        var questions = variantBallot.standardQuestion;
        Ensure.IsNotNull(questions, ErrorEnum.VotationGravityTransformerObjetsVariantBallotQuestionNull);
        Ensure.IsTrue(questions.Length == 2, ErrorEnum.VotationGravityTransformerObjetsVariantBallotInvalidQuestion);

        var objet1a = VariantBallotObjet(contestIdentification, voteidentification, questions[0], domaineofinfluence, voteDescription, ballotPosition);
        objets.Add(objet1a);

        var objet1b = VariantBallotObjet(contestIdentification, voteidentification, questions[1], domaineofinfluence, voteDescription, ballotPosition);
        objets.Add(objet1b);

        var tiebreak = variantBallot.tieBreakQuestion[0];

        var objet1c = VariantBallotTieBreakObjet(contestIdentification, voteidentification, tiebreak, domaineofinfluence, voteDescription, ballotPosition);
        objets.Add(objet1c);

        return objets.ToArray();
    }

    private VoteBo VariantBallotObjet(string contestIdentification,
        string voteidentification,
        standardQuestionType standardQuestionType,
        string domaineofinfluence,
        LabelLanguageValueBo[] voteDescription,
        int ballotPosition)
    {
        string libellefr = Libelle(standardQuestionType.ballotQuestion, languageType.fr);
        Libelle(standardQuestionType.ballotQuestion, languageType.de);
        LibelleTitre(standardQuestionType.ballotQuestion, languageType.fr);
        LibelleTitre(standardQuestionType.ballotQuestion, languageType.de);
        var ballotQuestion = BallotQuestion(standardQuestionType.ballotQuestion);
        var ballotQuestionTitle = BallotQuestionTitle(standardQuestionType.ballotQuestion);
        var complexite = Complexite(standardQuestionType.answerType);
        var reponses = Reponses(contestIdentification, voteidentification, standardQuestionType.questionIdentification, standardQuestionType.answer);

        var objet = new VoteBo
        {
            VoteIdentification = voteidentification,
            Complexite = complexite,
            ContestIdentifier = 0,
            DomaineDInfluence = domaineofinfluence,
            VoteDescription = voteDescription,
            Libelle = libellefr,
            BallotQuestion = ballotQuestion,
            BallotQuestionTitle = ballotQuestionTitle,
            NoCommune = 0,
            NoCommuneSpecified = false,
            NoObjet = ballotPosition,
            CodeObjet = standardQuestionType.questionNumber,
            Reponses = reponses,
            IsTieBreakQuestion = false,
        };

        return objet;
    }

    private VoteBo VariantBallotTieBreakObjet(string contestIdentification,
        string voteidentification,
        tieBreakQuestionType tieBreakQuestionType,
        string domaineofinfluence,
        LabelLanguageValueBo[] voteDescription,
        int ballotPosition)
    {
        string libellefr = Libelle(tieBreakQuestionType.ballotQuestion, languageType.fr);
        Libelle(tieBreakQuestionType.ballotQuestion, languageType.de);
        LibelleTitre(tieBreakQuestionType.ballotQuestion, languageType.fr);
        LibelleTitre(tieBreakQuestionType.ballotQuestion, languageType.de);
        var ballotQuestion = BallotQuestion(tieBreakQuestionType.ballotQuestion);
        var ballotQuestionTitle = BallotQuestionTitle(tieBreakQuestionType.ballotQuestion);
        var complexite = Complexite(tieBreakQuestionType.answerType);
        var reponses = Reponses(contestIdentification, voteidentification, tieBreakQuestionType.questionIdentification, tieBreakQuestionType.answer);

        var objet = new VoteBo
        {
            VoteIdentification = voteidentification,
            Complexite = complexite,
            ContestIdentifier = 0,
            DomaineDInfluence = domaineofinfluence,
            VoteDescription = voteDescription,
            Libelle = libellefr,
            BallotQuestion = ballotQuestion,
            BallotQuestionTitle = ballotQuestionTitle,
            NoCommune = 0,
            NoCommuneSpecified = false,
            NoObjet = ballotPosition,
            CodeObjet = tieBreakQuestionType.questionNumber,
            Reponses = reponses,
            IsTieBreakQuestion = true,
        };

        return objet;
    }
}
