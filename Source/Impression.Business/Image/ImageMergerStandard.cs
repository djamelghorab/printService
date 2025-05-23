// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Register;
using Impression.Bo.VotingCard;
using Impression.Business.Utils.Ext;
using Impression.Configuration.Interfaces;
using Impression.Contract;
using Impression.Enums;


namespace Impression.Business.Image;

public class ImageMergerStandard : IImageMerger
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ImageMergerStandard));

    private readonly IImageMergerConfig _imageMergerConfig;

    public ImageMergerStandard(IImageMergerConfig imageMergerConfig)
    {
        _imageMergerConfig = imageMergerConfig;

        Ensure.IsNotNull(_imageMergerConfig.ImageCanton, Error.ImageMergerStandardCtorImageCantonNull);
        Ensure.IsNotNull(_imageMergerConfig.ImageMunicipality, Error.ImageMergerStandardCtorImageMunicipalityNull);
        Ensure.IsNotNull(_imageMergerConfig.ImageOutgoingMailPriorityA, Error.ImageMergerStandardCtorImageOutgoingMailPriorityANull);
        Ensure.IsNotNull(_imageMergerConfig.ImageOutgoingMailPriorityB, Error.ImageMergerStandardCtorImageOutgoingMailPriorityBNull);

        Logger.Info("ImageMergerStandard config");
        Logger.Info("ImageCanton                      : [{0}]", _imageMergerConfig.ImageCanton);
        Logger.Info("ImageMunicipality                : [{0}]", _imageMergerConfig.ImageMunicipality);
        Logger.Info("ImageOutgoingMailPriorityA       : [{0}]", _imageMergerConfig.ImageOutgoingMailPriorityA);
        Logger.Info("ImageOutgoingMailPriorityB       : [{0}]", _imageMergerConfig.ImageOutgoingMailPriorityB);
    }

    public void Merge(VotingCardLayout votingCard)
    {
        if (votingCard == null)
        {
            return;
        }

        Logger.Info("Merge [Reference: {0}]", votingCard.VoterIdentification);

        SetImageCantonOrMunicipality(votingCard);
        SetImageOutgoingMailPriority(votingCard);
        votingCard.ImageReturnMailPriority = votingCard.ReturnMail;
    }

    internal void SetImageCantonOrMunicipality(VotingCardLayout votingCard)
    {
        string image;
        if (votingCard.VoterType == VoterType.SwissAbroad && (!string.IsNullOrEmpty(_imageMergerConfig.ImageMunicipalitySwissAbroad)))
        {
            image = _imageMergerConfig.ImageMunicipalitySwissAbroad;
        }
        else
        {
            if (string.IsNullOrEmpty(votingCard.MunicipalityId))
            {
                Logger.Error(Error.ImageMergerStandardMunicipalityIdIsNullOrEmpty,
                    "Voter Identification : [{0}]", votingCard.VoterIdentification);
                votingCard.ImageMunicipality = string.Empty;
                return;
            }

            image = string.Format(_imageMergerConfig.ImageMunicipality, votingCard.MunicipalityId);
        }

        votingCard.ImageMunicipality = image.FopPath();
    }

    private void SetImageOutgoingMailPriority(VotingCardLayout votingCard)
    {
        string image = votingCard.OutgoingMailPriorityType switch
        {
            Bo.VotingCard.PriorityType.A => _imageMergerConfig.ImageOutgoingMailPriorityA,
            Bo.VotingCard.PriorityType.B => _imageMergerConfig.ImageOutgoingMailPriorityB,
            _ => _imageMergerConfig.ImageOutgoingMailPriorityB,
        };
        votingCard.ImageOutgoingMailPriority = image.FopPath();
    }
}
