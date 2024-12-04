using Impression.Enums;

namespace Impression.Business.EvotingPrint;

public class CodeDisplayFormat : ICodeDisplayFormat
{
    private readonly int _codeValidationSize = 24;
    private readonly int _codeComfirmationSize = 9;
    private readonly int _codeFinalisationSize = 8;

    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(CodeDisplayFormat));

    public string FormatStartVotingKey(string startVotingKeyRaw)
    {
        if (startVotingKeyRaw.Length != _codeValidationSize)
        {
            Logger.Error(ErrorEnum.CodeDisplayFormatInvalidStartVotingKeySize);
            return startVotingKeyRaw;
        }

        string result = startVotingKeyRaw + new string(' ', _codeValidationSize);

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
        if (ballotCastingKeyRaw.Length != _codeComfirmationSize)
        {
            Logger.Error(ErrorEnum.CodeDisplayFormatInvalidBallotCastingKeySize);
            return ballotCastingKeyRaw;
        }

        string result = ballotCastingKeyRaw + new string(' ', _codeComfirmationSize);

        return string.Format("{0}  {1}  {2}",
                result.Substring(0, 4),
                result.Substring(4, 4),
                result.Substring(8, 1));
    }

    public string FormatVoteCastReturnCode(string voteCastReturnCodeRaw)
    {
        if (voteCastReturnCodeRaw.Length != _codeFinalisationSize)
        {
            Logger.Error(ErrorEnum.CodeDisplayFormatInvalidVoteCastReturnCodeSize);
            return voteCastReturnCodeRaw;
        }

        string result = voteCastReturnCodeRaw + new string(' ', 8);

        return string.Format("{0}  {1}",
            result.Substring(0, 4),
            result.Substring(4, 4));
    }
}
