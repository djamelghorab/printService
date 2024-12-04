using Impression.Enums;

namespace Impression.Business.EvotingConfig.NameLengthChecker;

public class CandidateNameLengthCheckerStandard : ICandidateNameLengthChecker
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(CandidateNameLengthCheckerStandard));

    private readonly bool _active;
    private readonly int _length;

    public CandidateNameLengthCheckerStandard(bool active, int length = 0)
    {
        _active = active;
        _length = length;
    }

    public bool IsCandidateNameLong(string candidateId, string nomprenom)
    {
        if (_active && nomprenom.Length > _length)
        {
            Logger.Warning(WarningEnum.ScrutinMergerNomPrenomIsLong,
                "Candidate Id : [{0}]",
                candidateId);
            return true;
        }

        return false;
    }
}