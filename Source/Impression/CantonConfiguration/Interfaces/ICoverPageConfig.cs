// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.CantonConfiguration.Interfaces;

public interface ICoverPageConfig
{
    string CoverBannerBeginning1 { get; }
    string CoverBannerBeginning2 { get; }
    string CoverBannerEnding { get; }
    string CoverApplication { get; }
    string CoverMedia { get; }
    string CoverNumberOfCopies { get; }
    string CoverPrintingType { get; }
    string CoverEnvelopeStuffing { get; }
    string CoverComment { get; }
    string CoverApplicationKern { get; }
    string CoverEnvelopeType { get; }
    string CoverProcessing { get; }
    string CoverDeliveryDay { get; }
}