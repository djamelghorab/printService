namespace Impression.Business.EvotingPrint;

public interface ICodeDisplayFormat
{
    string FormatStartVotingKey(string startVotingKeyRaw);

    string FormatBallotCastingKey(string ballotCastingKeyRaw);

    string FormatVoteCastReturnCode(string voteCastReturnCodeRaw);
}
