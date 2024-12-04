namespace Impression.Business.EvotingConfig.NameLengthChecker;

public interface ICandidateNameLengthChecker
{
    bool IsCandidateNameLong(string candidateId, string nomprenom);
}