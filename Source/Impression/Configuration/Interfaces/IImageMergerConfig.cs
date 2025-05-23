// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Configuration.Interfaces;

public interface IImageMergerConfig
{
    string ImageCanton { get; }
    string ImageMunicipality { get; }
    string ImageMunicipalitySwissAbroad { get; }
    string ImageOutgoingMailPriorityA { get; }
    string ImageOutgoingMailPriorityB { get; }
    string ImageDatamatrixFileReturnMail { get; }
    string ImageStartVotingKey { get; }
    string ImageBallotCastingKey { get; }
    string ImageVoteCastReturnCode { get; }
    string ImageChoiceReturnCode { get; }
}