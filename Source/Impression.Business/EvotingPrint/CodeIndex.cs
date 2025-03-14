// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingPrint;
using Impression.Contract;
using Impression.Enums;
using System.Collections.Generic;

namespace Impression.Business.EvotingPrint;

public class CodeIndex
{
    private readonly Dictionary<string, VotingCardCodeBo> _votingCardIndex = [];
    private readonly Dictionary<string, CodeIdentifierBo> _codeIdentifierIndex = [];

    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(CodeIndex));

    public VotingCardCodeBo VotingCard(string voterIdentification)
    {
        return _votingCardIndex[voterIdentification];
    }

    public bool ContainsVotingCard(string voterId)
    {
        return _votingCardIndex.ContainsKey(voterId);
    }

    public string GetCodeIdentifier(VotingCardCodeBo votingCard, string optionId)
    {
        string key = string.Format("{0}_{1}", votingCard.VoterIdentification, optionId);
        Ensure.IsTrue(_codeIdentifierIndex.ContainsKey(key), Error.CodeIndexIndexMismatch);
        return _codeIdentifierIndex[key].ChoiceReturnCode;
    }

    public bool ContainsCodeIdentifier(VotingCardCodeBo votingCard, string optionId)
    {
        string key = string.Format("{0}_{1}", votingCard.VoterIdentification, optionId);
        return _codeIdentifierIndex.ContainsKey(key);
    }

    public bool IsEmpty()
    {
        return _votingCardIndex.Count <= 0 || _codeIdentifierIndex.Count <= 0;
    }

    public void AddEvotingPrint(EvotingPrintBo evotingPrint)
    {
        foreach (var votingCard in evotingPrint.VotingCards)
        {
            AddVotingCard(votingCard.VoterIdentification, votingCard);
        }

        foreach (var votingCard in evotingPrint.VotingCards)
        {
            foreach (var option in votingCard.CodeIdentifiers)
            {
                AddCodeIdentifier(votingCard, option);
            }
        }
    }

    public void AddVotingCard(string voterId, VotingCardCodeBo votingCard)
    {
        if (!_votingCardIndex.TryAdd(voterId, votingCard))
        {
            Logger.Error(Error.CodeIndexAddVotingCardIndexAlreadyExists, "Key : [{0}]", voterId);
        }
    }

    public void AddCodeIdentifier(VotingCardCodeBo votingCard, CodeIdentifierBo codeIdentifier)
    {
        string key = string.Format("{0}_{1}", votingCard.VoterIdentification, codeIdentifier.Key);

        if (_codeIdentifierIndex.TryGetValue(key, out var value))
        {
            /// il est possible d'avoir des codes à double dans le fichier de Print
            /// Nous désactivons cette erreur uniquement dans le cas où la clé 
            /// et la valeur sont strictement identiques.
            /// 
            /// Cf : SwissPost_Combined_1x100\evoting-print\evoting-print_demo_21.xml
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

            var existingCodeIdentifier = value;
            if (existingCodeIdentifier.Key == codeIdentifier.Key
                && existingCodeIdentifier.ChoiceReturnCode == codeIdentifier.ChoiceReturnCode)
            {
                return;
            }
            Logger.Error(Error.CodeIndexAddCodeIdentifierIndexAlreadyExists, "Key : [{0}]", key);
        }
        else
        {
            _codeIdentifierIndex.Add(key, codeIdentifier);
        }
    }
}
