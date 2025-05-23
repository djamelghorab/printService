// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Register;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

namespace Impression.Business.EvotingConfig.Register;

public class CsvCountryProvider : ICsvCountryProvider
{
    private readonly Dictionary<string, CountryBo> _countriesById = [];
    private readonly Dictionary<string, CountryBo> _countriesByIso2 = [];

    public CsvCountryProvider(string fileName)
    {
        var assembly = Assembly.GetAssembly(typeof(CsvCountryProvider));
        var stream = assembly.GetManifestResourceStream(fileName);

        using var reader = new StreamReader(stream);
        string content = reader.ReadToEnd();
        PopulateCountry(content);
    }

    internal CsvCountryProvider(byte[] fileStream)
    {
        var encoding = Encoding.UTF8;
        string content = encoding.GetString(fileStream);
        PopulateCountry(content);
    }

    private void PopulateCountry(string content)
    {
        string[] lines = content.Split(Environment.NewLine.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);

        foreach (string line in lines)
        {
            string[] entries = line.Split(";".ToCharArray());
            var country = GenerateCountry(entries);

            if (country == null)
            {
                continue;
            }

            _countriesById.TryAdd(country.Id, country);
            _countriesByIso2.TryAdd(country.Iso2, country);
        }
    }

    private CountryBo GenerateCountry(string[] entries)
    {
        var country = new CountryBo
        {
            Id = entries[0],
            Iso2 = entries[1],
            Name = entries[2]
        };
        string streetAfterHouseNumber = entries[3];
        country.HasStreetAfterHouseNumber = !string.IsNullOrEmpty(streetAfterHouseNumber);
        string zipTown = entries[4];
        country.HasTownAfterZip = string.IsNullOrEmpty(zipTown);

        return string.IsNullOrEmpty(country.Name) ? null : country;
    }

    /// <summary>
    /// Finds a country by its ID.
    /// Returns false if no matching country is found, and sets the country to null.
    /// </summary>
    /// <param name="id">Example: 8100</param>
    public bool TryById(string id, out CountryBo country)
    {
        if (string.IsNullOrEmpty(id))
        {
            country = null;
            return false;
        }

        if (!_countriesById.TryGetValue(id, out var value))
        {
            country = null;
            return false;
        }

        country = value;
        return true;
    }

    /// <summary>
    /// Finds a country by its ISO2 code.
    /// Returns false if no matching country is found, and sets the country to null.
    /// </summary>
    /// <param name="iso2">Example: CH</param>
    public bool TryByIso2(string iso2, out CountryBo country)
    {
        if (string.IsNullOrEmpty(iso2))
        {
            country = null;
            return false;
        }

        if (!_countriesByIso2.TryGetValue(iso2, out var value))
        {
            country = null;
            return false;
        }

        country = value;
        return true;
    }
}