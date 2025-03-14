// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.VotingCard;

namespace Impression.Business.Image;

public interface IImageMerger
{
    void Merge(VotingCardLayout votingCard);
}
