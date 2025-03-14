// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Enums;

namespace Impression.Business.EvotingPrint;

public class CodeDisplayFormat : ICodeDisplayFormat
{
    private readonly int _startVotingKeySize = 24;
    private readonly int _ballotCastingKeySize = 9;
    private readonly int _voteCastReturnCodeSize = 8;

    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(CodeDisplayFormat));

    public string FormatStartVotingKey(string startVotingKeyRaw)
    {
        if (startVotingKeyRaw.Length != _startVotingKeySize)
        {
            Logger.Error(Error.CodeDisplayFormatInvalidStartVotingKeySize);
            return startVotingKeyRaw;
        }

        string result = startVotingKeyRaw + new string(' ', _startVotingKeySize);

        return string.Format("{0}  {1}  {2}  {3}  {4}  {5}",
            result.Substring(0, 4),
            result.Substring(4, 4),
            result.Substring(8, 4),
            result.Substring(12, 4),
            result.Substring(16, 4),
            result.Substring(20, 4));

    }

    public string FormatBallotCastingKey(string ballotCastingKeyRaw)
    {
        if (ballotCastingKeyRaw.Length != _ballotCastingKeySize)
        {
            Logger.Error(Error.CodeDisplayFormatInvalidBallotCastingKeySize);
            return ballotCastingKeyRaw;
        }

        string result = ballotCastingKeyRaw + new string(' ', _ballotCastingKeySize);

        return string.Format("{0}  {1}  {2}",
                result.Substring(0, 4),
                result.Substring(4, 4),
                result.Substring(8, 1));
    }

    public string FormatVoteCastReturnCode(string voteCastReturnCodeRaw)
    {
        if (voteCastReturnCodeRaw.Length != _voteCastReturnCodeSize)
        {
            Logger.Error(Error.CodeDisplayFormatInvalidVoteCastReturnCodeSize);
            return voteCastReturnCodeRaw;
        }

        string result = voteCastReturnCodeRaw + new string(' ', 8);

        return string.Format("{0}  {1}",
            result.Substring(0, 4),
            result.Substring(4, 4));
    }
}
