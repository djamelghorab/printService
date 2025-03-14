// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Business.EvotingConfig.NameLengthChecker;

public interface ICandidateNameLengthChecker
{
    bool IsCandidateNameTooLong(string candidateId, string familyNameCallName);
}