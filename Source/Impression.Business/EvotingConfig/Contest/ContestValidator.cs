// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.VotingCard;
using Impression.Enums;


namespace Impression.Business.EvotingConfig.Contest;

public class ContestValidator
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ContestValidator));

    /// <summary>
    /// Check that contest has at least one vote or election.
    /// </summary>
    /// <param name="votingCardLayout"></param>
    /// <returns>The boolean is mainly useful for unit tests</returns>
    public bool Valid(VotingCardLayout votingCardLayout)
    {
        bool hasElection = votingCardLayout.Elections != null && votingCardLayout.Elections.Count > 0;

        bool hasVote = votingCardLayout.Votes != null && votingCardLayout.Votes.Count > 0;

        if (!hasElection && !hasVote)
        {
            Logger.Error(Error.ContestValidatorValidNeitherElectionNorVote,
                "Reference : {0}", votingCardLayout.VoterIdentification);

            return false;
        }

        return true;
    }
}