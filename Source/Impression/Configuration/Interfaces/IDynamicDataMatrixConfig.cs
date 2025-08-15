// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Configuration.Interfaces;

public interface IDynamicDataMatrixConfig
{
    string DmcGenerationDir { get; }
    string DmcType { get; }
    string DmcOrderNumber { get; }
    string DmcConsignmentNumber { get; }
    string DmcAddressBlockFunction { get; }
    string DmcAddressIdReturnAddress { get; }
    string DmcFrankingLicenseNumber { get; }
}