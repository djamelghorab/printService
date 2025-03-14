// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Bo.EvotingConfig.Register;

public class CountryBo
{
    public string Iso2 { get; set; }
    public string Name { get; set; }
    public string Id { get; set; }
    public bool HasStreetAfterHouseNumber { get; set; }
    public bool HasTownAfterZip { get; set; }
}