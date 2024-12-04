using Impression.Bo.EvotingPrint;
using Impression.Contract;
using Impression.Enums;
using System.Collections.Generic;

namespace Impression.Business.EvotingPrint;

public class CodeIndex
{
    private readonly Dictionary<string, VotingCardBo> _voterIndex = [];
    private readonly Dictionary<string, CodeIdentifierBo> _optionIndex = [];

    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(CodeIndex));

    public VotingCardBo Voter(string voterId)
    {
        return _voterIndex[voterId];
    }

    public bool ContainsVoter(string voterId)
    {
        return _voterIndex.ContainsKey(voterId);
    }

    public string Option(VotingCardBo voter, string optionId)
    {
        string key = string.Format("{0}_{1}", voter.VoterIdentification, optionId);
        Ensure.IsTrue(_optionIndex.ContainsKey(key), ErrorEnum.CodeIndexIndexMismatch);
        return _optionIndex[key].ChoiceReturnCode;
    }

    public bool ContainsOption(VotingCardBo voter, string optionId)
    {
        string key = string.Format("{0}_{1}", voter.VoterIdentification, optionId);
        return _optionIndex.ContainsKey(key);
    }

    public bool IsEmpty()
    {
        return _voterIndex.Count <= 0 || _optionIndex.Count <= 0;
    }

    public void AddEvotingPrint(EvotingPrintBo evotingPrint)
    {
        foreach (var votingCard in evotingPrint.VotingCards)
        {
            AddVoter(votingCard.VoterIdentification, votingCard);
        }

        foreach (var votingCard in evotingPrint.VotingCards)
        {
            foreach (var option in votingCard.CodeIdentifiers)
            {
                AddOption(votingCard, option);
            }
        }
    }

    public void AddVoter(string voterid, VotingCardBo voter)
    {
        if (_voterIndex.ContainsKey(voterid))
        {
            Logger.Error(ErrorEnum.CodeIndexAddVoterIndexAlreadyExists, "Key : [{0}]", voterid);
        }
        else
        {
            _voterIndex.Add(voterid, voter);
        }
    }

    public void AddOption(VotingCardBo voter, CodeIdentifierBo o)
    {
        string key = string.Format("{0}_{1}", voter.VoterIdentification, o.Key);

        if (_optionIndex.ContainsKey(key))
        {
            /// il est possible d'avoir des codes à double dans le fichier de Print
            /// Nous désactivons cette erreur uniquement dans le cas où la clé 
            /// et la valeur sont strictement identiques.
            /// 
            /// Cf : Poste_Gravity_Election2019\evoting-print\evoting-print_demo_21.xml
            /// 
            /// <votingCard>
            /// <election>
            /// 	<list>
            /// 		<listIdentification>L1</listIdentification>
            /// 		<candidate>
            /// 			<candidateListIdentification>a1594175-ddaa-3dd2-9eb6-c4727faa338c</candidateListIdentification>
            /// 			<choiceCode>2357</choiceCode>
            /// 			<choiceCode>6039</choiceCode>
            /// 		</candidate>
            /// 		<candidate>
            /// 			<candidateListIdentification>a1594175-ddaa-3dd2-9eb6-c4727faa338c</candidateListIdentification>
            /// 			<choiceCode>2357</choiceCode>
            /// 			<choiceCode>6039</choiceCode>
            /// 		</candidate>

            var exists = _optionIndex[key];
            if (exists.Key == o.Key
                && exists.ChoiceReturnCode == o.ChoiceReturnCode)
            {
                return;
            }
            Logger.Error(ErrorEnum.CodeIndexAddOptionIndexAlreadyExists, "Key : [{0}]", key);
        }
        else
        {
            _optionIndex.Add(key, o);
        }
    }
}
