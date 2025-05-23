// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Configuration.Interfaces;

public interface IElectorCsvConfig
{
    string CsvCountryAddresses { get; }
    string CsvCourtesyTitles { get; }
}