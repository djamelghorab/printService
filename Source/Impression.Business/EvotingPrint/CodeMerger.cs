// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingPrint;
using Impression.Bo.VotingCard;
using Impression.Business.Utils.Code128;
using Impression.Enums;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Impression.Business.EvotingPrint;

public class CodeMerger
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(CodeMerger));

    private readonly Code128BConverter _code128BConverter;
    private readonly ICodeDisplayFormat _codeDisplayFormat;

    public CodeMerger(
        Code128BConverter code128BConverter,
        ICodeDisplayFormat codeDisplayFormat)
    {
        _code128BConverter = code128BConverter;
        _codeDisplayFormat = codeDisplayFormat;
    }

    public bool Merge(VotingCardLayout votingCard, CodeIndex codeIndex)
    {
        Logger.Debug("[CarteVoteId: {0}] Merge e-voting return choice codes", votingCard.VoterIdentification);

        string voterId = votingCard.VoterIdentification;

        if (!codeIndex.ContainsVotingCard(voterId))
        {
            Logger.Error(Error.CodeMergerMergeVoterIdNotFoundInIndex, "VoterId not found [VoterId: {0}]", voterId);
            return false;
        }
        var voter = codeIndex.VotingCard(voterId);

        votingCard.StartVotingKey = _codeDisplayFormat.FormatStartVotingKey(voter.StartVotingKey);
        votingCard.BallotCastingKey = _codeDisplayFormat.FormatBallotCastingKey(voter.BallotCastingKey);
        votingCard.VoteCastReturnCode = _codeDisplayFormat.FormatVoteCastReturnCode(voter.VoteCastReturnCode);

        // 20160426
        // Pour le code barre et la ReferenceElecteurFribourg,
        // il faut utiliser le votingCardId (qui se trouve dans le fichier e-voting print)
        string votingCardId = voter.VotingCardId;
        votingCard.VotingCardId = string.IsNullOrEmpty(votingCardId) ? string.Empty : votingCardId;

        if (!string.IsNullOrEmpty(votingCardId))
        {
            _code128BConverter.TryConvertTo128B(votingCardId, out string barcode128);
            votingCard.AdditionalInformationValue = votingCardId;
            votingCard.Barcode128 = barcode128;
            votingCard.VotingCardIdFormatted = FormatterVotingCardId(votingCardId);
        }

        MergeVotes(votingCard, codeIndex, voter);
        MergeInitiativeCounterProposal(votingCard);
        MergeElections(votingCard, codeIndex, voter);

        return true;
    }

    private const string VotingCardIdFormat = "^([0-9a-zA-Z]{5})([0-9a-zA-Z]{5})([0-9a-zA-Z]{5})([0-9a-zA-Z]{5})([0-9a-zA-Z]{5})([0-9a-zA-Z]{5})([0-9a-zA-Z]{2})$";
    private readonly Regex _votingCardIdRegex = new(VotingCardIdFormat, RegexOptions.Compiled, TimeSpan.FromSeconds(1));

    public string FormatterVotingCardId(string votingCardId)
    {
        if (string.IsNullOrEmpty(votingCardId))
        {
            return string.Empty;
        }

        var match = _votingCardIdRegex.Match(votingCardId);
        if (!match.Success)
        {
            return votingCardId;
        }

        string result = string.Format("{0} {1} {2} {3} {4} {5} {6}",
            match.Groups[1].Value,
            match.Groups[2].Value,
            match.Groups[3].Value,
            match.Groups[4].Value,
            match.Groups[5].Value,
            match.Groups[6].Value,
            match.Groups[7].Value
            );

        return result;
    }

    private void MergeInitiativeCounterProposal(VotingCardLayout votingCard)
    {
        var votes = votingCard.Votes ?? [];

        foreach (var vote in votes)
        {
            vote.HasInitiativeOrCounterProposal = IsInitiativeCounterProposal(vote.Questions);
        }
    }

    private bool IsInitiativeCounterProposal(List<Question> questions)
    {
        bool isInitiativeCouterProposal = false;

        foreach (var question in questions)
        {
            if (!string.IsNullOrEmpty(question.Initiative))
            {
                isInitiativeCouterProposal = true;
                break;
            }

            if (!string.IsNullOrEmpty(question.CounterProposal))
            {
                isInitiativeCouterProposal = true;
                break;
            }
        }

        return isInitiativeCouterProposal;
    }

    private void MergeVotes(
        VotingCardLayout votingCardLayout,
        CodeIndex index,
        VotingCardCodeBo votingCardCode)
    {
        var questions = new List<Question>();
        var votes = new List<Vote>();

        votes.AddRange(votingCardLayout.Votes ?? []);

        //Afin que le traitement d'après soit effectué également sur les groupes de votations
        foreach (var vote in votes)
        {
            questions.AddRange(vote.Questions);
        }

        foreach (var question in questions)
        {
            if (question == null)
            {
                continue;
            }

            question.Yes = ReturnCode(index, votingCardCode, question.YesIdentificationCode);
            question.No = ReturnCode(index, votingCardCode, question.NoIdentificationCode);
            question.Blank = ReturnCode(index, votingCardCode, question.BlankIdentificationCode);
            question.Initiative = ReturnCode(index, votingCardCode, question.InitiativeIdentificationCode);
            question.CounterProposal = ReturnCode(index, votingCardCode, question.CounterProposalIdentificationCode);

            foreach (var answer in question.Answers)
            {
                answer.ChoiceReturnCode = ReturnCode(index, votingCardCode, answer.CodeOptionId);
            }
        }
    }

    private string ReturnCode(
        CodeIndex index,
        VotingCardCodeBo votingCardCode,
        string codeKey)
    {
        if (string.IsNullOrEmpty(codeKey))
        {
            return string.Empty;
        }

        if (!index.ContainsCodeIdentifier(votingCardCode, codeKey))
        {
            Logger.Error(Error.CodeMergerReturnCodeOptionidNotFound, "[voterId: {0}, codeKey: {1}]", votingCardCode.VoterIdentification, codeKey);
            return string.Empty;
        }

        return index.GetCodeIdentifier(votingCardCode, codeKey);
    }

    private void MergeElections(
        VotingCardLayout votingCardLayout,
        CodeIndex index,
        VotingCardCodeBo votingCardCode)
    {
        var elections = new List<Election>();

        if (votingCardLayout.Elections != null)
        {
            elections.AddRange(votingCardLayout.Elections);
        }

        foreach (var election in elections)
        {
            if (election == null)
            {
                continue;
            }

            MergeElection(index, votingCardCode, election);
        }
    }

    private void MergeElection(
        CodeIndex index,
        VotingCardCodeBo votingCardCode,
        Election election)
    {
        if (election.CenteredType == CenteredType.CandidateCentered)
        {
            MergeElectionCandidateCentered(index, votingCardCode, election);
            return;
        }

        MergeElectionPartyCentered(index, votingCardCode, election);
    }

    private void MergeElectionPartyCentered(
        CodeIndex index,
        VotingCardCodeBo votingCardCode,
        Election election)
    {
        foreach (var list in election.Lists)
        {
            if (list == null)
            {
                continue;
            }

            string code1 = string.Empty;

            if (!index.ContainsCodeIdentifier(votingCardCode, list.Code1OptionId))
            {
                LogCode1OptionIdentifierNotFound(votingCardCode, list.Code1OptionId);
            }
            else
            {
                code1 = index.GetCodeIdentifier(votingCardCode, list.Code1OptionId);
            }

            string code2 = index.ContainsCodeIdentifier(votingCardCode, list.Code2OptionId)
                ? index.GetCodeIdentifier(votingCardCode, list.Code2OptionId)
                : string.Empty;

            MergeList(index, votingCardCode, list, code1, code2);
        }
    }

    private void MergeElectionCandidateCentered(
        CodeIndex index,
        VotingCardCodeBo votingCardCode,
        Election election)
    {
        foreach (var list in election.Lists)
        {
            if (list == null)
            {
                continue;
            }

            MergeList(index, votingCardCode, list, string.Empty, string.Empty);
        }
    }

    private void MergeList(
        CodeIndex index,
        VotingCardCodeBo votingCardCode,
        ElectoralList list,
        string code1,
        string code2)
    {
        list.Code1 = code1;
        list.Code2 = code2;

        MergeCandidate(index, votingCardCode, list);
    }

    private void LogCode1OptionIdentifierNotFound(
        VotingCardCodeBo voter,
        string code1OptionId)
    {
        Logger.Error(Error.CodeMergerMergeListCode1OptionIdNotFound, "Code1OptionIdNotFound [voterid: {0}, Code1OptionId: {1}]", voter.VoterIdentification, code1OptionId);
    }

    private void MergeCandidate(
        CodeIndex index,
        VotingCardCodeBo votingCardCode,
        ElectoralList list)
    {
        foreach (var candidate in list.Candidates)
        {
            if (candidate == null)
            {
                continue;
            }

            string code1 = string.Empty;

            if (!index.ContainsCodeIdentifier(votingCardCode, candidate.Code1OptionId))
            {
                Logger.Error(Error.CodeMergerMergeCandidateCode1OptionIdNotFound, "Code1OptionIdNotFound [voterid: {0}, Code1OptionId: {1}]", votingCardCode.VoterIdentification, candidate.Code1OptionId);
            }
            else
            {
                code1 = index.GetCodeIdentifier(votingCardCode, candidate.Code1OptionId);
            }

            candidate.Code1 = code1;
            candidate.Code2 = index.ContainsCodeIdentifier(votingCardCode, candidate.Code2OptionId) ? index.GetCodeIdentifier(votingCardCode, candidate.Code2OptionId) : string.Empty;
            candidate.Code3 = index.ContainsCodeIdentifier(votingCardCode, candidate.Code3OptionId) ? index.GetCodeIdentifier(votingCardCode, candidate.Code3OptionId) : string.Empty;
        }
    }
}
