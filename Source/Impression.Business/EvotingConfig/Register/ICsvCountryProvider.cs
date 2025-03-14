// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Register;

namespace Impression.Business.EvotingConfig.Register;

public interface ICsvCountryProvider
{
    bool TryByIso2(string iso2, out CountryBo country);
}