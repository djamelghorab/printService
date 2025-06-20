// (c) Copyright 2025 Swiss Post Ltd.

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

    public bool IsCandidateNameTooLong(string candidateId, string familyNameCallName)
    {
        if (_active && familyNameCallName.Length > _length)
        {
            Logger.Warning(Warning.CandidateNameLengthCheckerStandardFamilyNameCallNameTooLong,
                "Candidate Id : [{0}]",
                candidateId);
            return true;
        }

        return false;
    }
}