using Impression.Bo.CarteVote;
using Impression.Bo.EvotingPrint;
using Impression.Business.Utils.Code128;
using Impression.Enums;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using BoElection = Impression.Bo.CarteVote.Election;

namespace Impression.Business.EvotingPrint;

public class CodeMerger
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(CodeMerger));

    private readonly Code128BConverter _code128BConverter;
    private readonly ICodeDisplayFormat _codeDisplayFormat;

    public CodeMerger(Code128BConverter code128BConverter, ICodeDisplayFormat codeDisplayFormat)
    {
        _code128BConverter = code128BConverter;
        _codeDisplayFormat = codeDisplayFormat;
    }

    public bool Merge(CarteVote c, CodeIndex index)
    {
        Logger.Debug("[CarteVoteId: {0}] Merge e-voting return choice codes", c.VoterIdentification);

        string voterid = c.VoterIdentification;

        if (!index.ContainsVoter(voterid))
        {
            Logger.Error(ErrorEnum.CodeMergerMergeVoterIdNotFound, "VoterId not found [VoterId: {0}]", voterid);
            return false;
        }
        var voter = index.Voter(voterid);

        c.CodeValidation = _codeDisplayFormat.FormatStartVotingKey(voter.StartVotingKey);

        c.CodeConfirmation = _codeDisplayFormat.FormatBallotCastingKey(voter.BallotCastingKey);

        c.CodeFinalisation = _codeDisplayFormat.FormatVoteCastReturnCode(voter.VoteCastReturnCode);

        // 20160426
        // Pour le code barre et la ReferenceElecteurFribourg,
        // il faut utiliser le votingCardId (qui se trouve dans le fichier e-voting print)
        string votingcardid = voter.VotingCardId;
        c.VotingCardId = string.IsNullOrEmpty(votingcardid) ? string.Empty : votingcardid;

        if (!string.IsNullOrEmpty(votingcardid))
        {
            _code128BConverter.TryConvertTo128B(votingcardid, out string code128);
            c.RefElecteurFribourg = votingcardid;
            c.CodeBarre = code128;
            c.RefElecteurPrintStandard = RefElecteurPrintStandard(votingcardid);
        }

        MergeVotations(c, index, voter);
        MergeInitiativeContreProjet(c);
        MergeElections(c, index, voter);

        return true;
    }

    private const string sRefElecteurStandardRegex = "^([0-9a-zA-Z]{5})([0-9a-zA-Z]{5})([0-9a-zA-Z]{5})([0-9a-zA-Z]{5})([0-9a-zA-Z]{5})([0-9a-zA-Z]{5})([0-9a-zA-Z]{2})$";
    private readonly Regex _refElecteurStandard = new(sRefElecteurStandardRegex, RegexOptions.Compiled);

    public string RefElecteurPrintStandard(string refElecteurStandard)
    {
        if (string.IsNullOrEmpty(refElecteurStandard))
        {
            return string.Empty;
        }

        var match = _refElecteurStandard.Match(refElecteurStandard);
        if (!match.Success)
        {
            return refElecteurStandard;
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

    private void MergeInitiativeContreProjet(CarteVote c)
    {
        var groupeVotation = c.GroupeVotation ?? new List<GroupeVotation>();

        InitiativeContreProjetFribourg(groupeVotation);
    }

    private void InitiativeContreProjetFribourg(List<GroupeVotation> groupesVotations)
    {
        if (groupesVotations == null)
        {
            return;
        }

        foreach (var groupeVotations in groupesVotations)
        {
            groupeVotations.InitiativeContreProjet = InitiativeContreProjet(groupeVotations.Votation);
        }
    }

    private bool InitiativeContreProjet(List<Votation> votations)
    {
        bool initiativecontreprojet = false;
        foreach (var v in votations)
        {
            if (!string.IsNullOrEmpty(v.Initiative))
            {
                initiativecontreprojet = true;
                break;
            }

            if (!string.IsNullOrEmpty(v.ContreProjet))
            {
                initiativecontreprojet = true;
                break;
            }
        }
        return initiativecontreprojet;
    }

    private void MergeVotations(CarteVote c, CodeIndex index, VotingCardBo voter)
    {
        var votations = new List<Votation>();
        var groupeVotation = new List<GroupeVotation>();

        groupeVotation.AddRange(c.GroupeVotation ?? new List<GroupeVotation>());

        //Afin que le traitement d'après soit effectué également sur les groupes de votations
        foreach (var v in groupeVotation)
        {
            votations.AddRange(v.Votation);
        }

        foreach (var v in votations)
        {
            if (v == null)
            {
                continue;
            }

            v.Oui = ReturnCode(index, voter, v.OuiOptionId);
            v.Non = ReturnCode(index, voter, v.NonOptionId);
            v.Blanc = ReturnCode(index, voter, v.BlancOptionId);
            v.Initiative = ReturnCode(index, voter, v.InitiativeOptionId);
            v.ContreProjet = ReturnCode(index, voter, v.ContreProjetOptionId);

            foreach (var answer in v.Answers)
            {
                answer.ChoiceReturnCode = ReturnCode(index, voter, answer.CodeOptionId);
            }
        }
    }

    private string ReturnCode(CodeIndex index, VotingCardBo voter, string optionid)
    {
        if (string.IsNullOrEmpty(optionid))
        {
            return string.Empty;
        }

        if (!index.ContainsOption(voter, optionid))
        {
            Logger.Error(ErrorEnum.CodeMergerReturnCodeOptionidNotFound, "OptionidNotFound [voterid: {0}, Optionid: {1}]", voter.VoterIdentification, optionid);
            return string.Empty;
        }
        return index.Option(voter, optionid);
    }

    private void MergeElections(CarteVote c, CodeIndex ix, VotingCardBo voter)
    {
        var elections = new List<BoElection>();

        if (c.Elections != null)
        {
            elections.AddRange(c.Elections);
        }

        foreach (var e in elections)
        {
            if (e == null)
            {
                continue;
            }
            MergeElection(ix, voter, e);
        }
    }

    private void MergeElection(CodeIndex index, VotingCardBo voter, BoElection e)
    {
        if (e.CenteredType == CenteredTypeEnum.CandidateCentered)
        {
            MergeElectionCandidateCentered(index, voter, e);
            return;
        }

        MergeElectionPartyCentered(index, voter, e);
    }

    private void MergeElectionPartyCentered(CodeIndex index, VotingCardBo voter, BoElection e)
    {
        foreach (var l in e.Listes)
        {
            if (l == null)
            {
                continue;
            }

            string option1 = string.Empty;

            if (!index.ContainsOption(voter, l.Code1OptionId))
            {
                LogCode1OptionIdNotFound(voter, l.Code1OptionId);
            }
            else
            {
                option1 = index.Option(voter, l.Code1OptionId);
            }

            string option2 = index.ContainsOption(voter, l.Code2OptionId)
                ? index.Option(voter, l.Code2OptionId)
                : string.Empty;

            MergeListe(index, voter, l, option1, option2);
        }
    }

    private void MergeElectionCandidateCentered(CodeIndex index, VotingCardBo voter, BoElection e)
    {
        foreach (var l in e.Listes)
        {
            if (l == null)
            {
                continue;
            }

            MergeListe(index, voter, l, string.Empty, string.Empty);
        }
    }

    private void MergeListe(CodeIndex ix,
        VotingCardBo voter,
        Liste liste,
        string option1,
        string option2)
    {
        liste.Code1 = option1;
        liste.Code2 = option2;

        MergeCandidat(ix, voter, liste);
    }

    private void LogCode1OptionIdNotFound(VotingCardBo voter, string code1OptionId)
    {
        Logger.Error(ErrorEnum.CodeMergerMergeListeCode1OptionIdNotFound, "Code1OptionIdNotFound [voterid: {0}, Code1OptionId: {1}]", voter.VoterIdentification, code1OptionId);
    }

    private void MergeCandidat(CodeIndex ix, VotingCardBo voter, Liste li)
    {
        foreach (var ca in li.Candidats)
        {
            if (ca == null)
            {
                continue;
            }

            string option1 = string.Empty;
            if (!ix.ContainsOption(voter, ca.Code1OptionId))
            {
                Logger.Error(ErrorEnum.CodeMergerMergeCandidatCode1OptionIdNotFound, "Code1OptionIdNotFound [voterid: {0}, Code1OptionId: {1}]", voter.VoterIdentification, ca.Code1OptionId);
            }
            else
            {
                option1 = ix.Option(voter, ca.Code1OptionId);
            }
            ca.Code1 = option1;

            ca.Code2 = ix.ContainsOption(voter, ca.Code2OptionId) ? ix.Option(voter, ca.Code2OptionId) : string.Empty;

            ca.Code3 = ix.ContainsOption(voter, ca.Code3OptionId) ? ix.Option(voter, ca.Code3OptionId) : string.Empty;
        }
    }
}
