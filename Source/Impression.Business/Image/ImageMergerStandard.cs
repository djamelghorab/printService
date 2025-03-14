// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Register;
using Impression.Bo.VotingCard;
using Impression.Business.Utils.Ext;
using Impression.CantonConfiguration.Interfaces;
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
        Ensure.IsNotNull(_imageMergerConfig.ImageReturnPleaseApplyPostage, Error.ImageMergerStandardCtorImageReturnPleaseApplyPostageNull);
        Ensure.IsNotNull(_imageMergerConfig.ImageReturnNoPostageA, Error.ImageMergerStandardCtorImageReturnNoPostageANull);
        Ensure.IsNotNull(_imageMergerConfig.ImageReturnNoPostageSwissPaidA, Error.ImageMergerStandardCtorImageReturnNoPostageSwissPaidANull);
        Ensure.IsNotNull(_imageMergerConfig.ImageReturnNoPostageSwissPaidB, Error.ImageMergerStandardCtorImageReturnNoPostageSwissPaidBNull);
        Ensure.IsNotNull(_imageMergerConfig.ImageReturnSwissPostECRNoPostage, Error.ImageMergerStandardCtorImageReturnSwissPostECRNoPostageNull);

        Logger.Info("ImageMergerStandard config");
        Logger.Info("ImageCanton                      : [{0}]", _imageMergerConfig.ImageCanton);
        Logger.Info("ImageMunicipality                : [{0}]", _imageMergerConfig.ImageMunicipality);
        Logger.Info("ImageOutgoingMailPriorityA       : [{0}]", _imageMergerConfig.ImageOutgoingMailPriorityA);
        Logger.Info("ImageOutgoingMailPriorityB       : [{0}]", _imageMergerConfig.ImageOutgoingMailPriorityB);
        Logger.Info("ImageReturnPleaseApplyPostage    : [{0}]", _imageMergerConfig.ImageReturnPleaseApplyPostage);
        Logger.Info("ImageReturnNoPostageA            : [{0}]", _imageMergerConfig.ImageReturnNoPostageA);
        Logger.Info("ImageReturnNoPostageSwissPaidA   : [{0}]", _imageMergerConfig.ImageReturnNoPostageSwissPaidA);
        Logger.Info("ImageReturnNoPostageSwissPaidB   : [{0}]", _imageMergerConfig.ImageReturnNoPostageSwissPaidB);
        Logger.Info("ImageReturnSwissPostECRNoPostage : [{0}]", _imageMergerConfig.ImageReturnSwissPostECRNoPostage);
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
        SetImageReturnMailPriority(votingCard);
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
            PriorityType.A => _imageMergerConfig.ImageOutgoingMailPriorityA,
            PriorityType.B => _imageMergerConfig.ImageOutgoingMailPriorityB,
            _ => _imageMergerConfig.ImageOutgoingMailPriorityB,
        };
        votingCard.ImageOutgoingMailPriority = image.FopPath();
    }

    private void SetImageReturnMailPriority(VotingCardLayout votingCard)
    {
        string image = votingCard.ReturnMail switch
        {
            ReturnMailType.NoImage => _imageMergerConfig.ImageReturnEmpty,
            ReturnMailType.PleaseApplyPostage => _imageMergerConfig.ImageReturnPleaseApplyPostage,
            ReturnMailType.NoPostageA => _imageMergerConfig.ImageReturnNoPostageA,
            ReturnMailType.NoPostageSwissPaidA => _imageMergerConfig.ImageReturnNoPostageSwissPaidA,
            ReturnMailType.NoPostageSwissPaidB => _imageMergerConfig.ImageReturnNoPostageSwissPaidB,
            ReturnMailType.SwissPostECRNoPostage => _imageMergerConfig.ImageReturnSwissPostECRNoPostage,
            ReturnMailType.SwissPostBGASNoPostageBold => _imageMergerConfig.ImageReturnSwissPostBGASNoPostageBold,
            _ => _imageMergerConfig.ImageReturnPleaseApplyPostage,
        };
        votingCard.ImageReturnMailPriority = image.FopPath();
    }
}
