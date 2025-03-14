// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.CantonConfiguration.Interfaces;

public interface IImageMergerConfig
{
    string ImageCanton { get; }
    string ImageMunicipality { get; }
    string ImageMunicipalitySwissAbroad { get; }
    string ImageOutgoingMailPriorityA { get; }
    string ImageOutgoingMailPriorityB { get; }
    string ImageReturnEmpty { get; }
    string ImageReturnPleaseApplyPostage { get; }
    string ImageReturnNoPostageA { get; }
    string ImageReturnNoPostageSwissPaidA { get; }
    string ImageReturnNoPostageSwissPaidB { get; }
    string ImageReturnSwissPostECRNoPostage { get; }
    string ImageReturnSwissPostBGASNoPostageBold { get; }
    string ImageDatamatrixFileReturnMail { get; }
    string ImageArrow { get; }
    string ImageStartVotingKey { get; }
    string ImageBallotCastingKey { get; }
    string ImageVoteCastReturnCode { get; }
    string ImageChoiceReturnCode { get; }
}