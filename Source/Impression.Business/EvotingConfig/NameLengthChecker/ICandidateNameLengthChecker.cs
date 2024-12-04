namespace Impression.Business.EvotingConfig.NameLengthChecker;

public interface ICandidateNameLengthChecker
{
    bool IsCandidateNameTooLong(string candidateId, string familyNameCallName);
}