// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.CantonConfiguration.Interfaces;

public interface IAddressTransformerConfig
{
    bool AddressHasSirMme { get; }
    bool AddressHasSameLineSirMmeLastNameFirstName { get; }
    bool AddressHasTitle { get; }
    int MinimumAddressLinesNumber { get; }
    int MaximumAddressLinesNumber { get; }
}