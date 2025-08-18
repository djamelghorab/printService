// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Configuration.Interfaces;
using Impression.Enums;

namespace Impression.Business.EvotingConfig.NameLengthChecker;

public class CandidateNameLengthChecker : ICandidateNameLengthChecker
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(CandidateNameLengthChecker));

    private readonly int _maxLength;

    public CandidateNameLengthChecker(IContestMergerConfig contestMergerConfig)
    {
        _maxLength = contestMergerConfig.ElectionCandidateSurnameFirstNameMaximumLength;
    }

    public bool IsCandidateNameTooLong(string candidateId, string familyNameCallName)
    {
        if (familyNameCallName.Length > _maxLength)
        {
            Logger.Warning(Warning.CandidateNameLengthCheckerFamilyNameCallNameTooLong,
                "Candidate Id : [{0}]",
                candidateId);
            return true;
        }

        return false;
    }
}