// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.VotingCard;
using Impression.Business.Utils.Ext;
using Impression.CantonConfiguration.Interfaces;
using Impression.Contract;
using Impression.Enums;


namespace Impression.Business.Image;

public class ImageMergerSwissPost : IImageMerger
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ImageMergerSwissPost));

    private readonly IImageMergerConfig _imageMergerConfig;

    public ImageMergerSwissPost(IImageMergerConfig imageMergerConfig)
    {
        _imageMergerConfig = imageMergerConfig;

        Ensure.IsNotNull(_imageMergerConfig.ImageCanton, Error.ImageMergerSwissPostCtorImageCantonNull);
        Ensure.IsNotNull(_imageMergerConfig.ImageOutgoingMailPriorityA, Error.ImageMergerSwissPostCtorImageOutgoingMailPriorityANull);
        Ensure.IsNotNull(_imageMergerConfig.ImageReturnNoPostageSwissPaidA, Error.ImageMergerSwissPostCtorImageReturnNoPostageSwissPaidANull);

        Logger.Info("ImageMergerPoste config");
        Logger.Info("ImageCanton                    : [{0}]", _imageMergerConfig.ImageCanton);
        Logger.Info("ImageOutgoingMailPriorityA     : [{0}]", _imageMergerConfig.ImageOutgoingMailPriorityA);
        Logger.Info("ImageReturnNoPostageSwissPaidA : [{0}]", _imageMergerConfig.ImageReturnNoPostageSwissPaidA);
    }

    public void Merge(VotingCardLayout votingCard)
    {
        Logger.Info("Merge [Reference: {0}]", votingCard.VoterIdentification);

        votingCard.ImageCanton = _imageMergerConfig.ImageCanton.FopPath();
        votingCard.ImageOutgoingMailPriority = _imageMergerConfig.ImageOutgoingMailPriorityA.FopPath();
        votingCard.ImageReturnMailPriority = _imageMergerConfig.ImageReturnNoPostageSwissPaidA.FopPath();
    }
}
