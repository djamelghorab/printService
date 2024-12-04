using Impression.Bo.EvotingConfig.Register;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Impression.Business.EvotingConfig.Register;

public class CsvCountryProvider : ICsvCountryProvider
{
    private readonly Dictionary<string, CountryBo> _countriesById = new();
    private readonly Dictionary<string, CountryBo> _countriesByIso2 = new();

    public List<string> Iso2 => _countriesByIso2.Keys.ToList();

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

            if (!_countriesById.ContainsKey(country.Id))
            {
                _countriesById.Add(country.Id, country);
            }
            if (!_countriesByIso2.ContainsKey(country.Iso2))
            {
                _countriesByIso2.Add(country.Iso2, country);
            }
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
        string numberStreet = entries[3];
        country.NumberStreet = !string.IsNullOrEmpty(numberStreet);
        string zipTown = entries[4];
        country.ZipTown = string.IsNullOrEmpty(zipTown) ? ZipTown.SameLineZipTown : ZipTown.SameLineTownZip;

        return string.IsNullOrEmpty(country.Name) ? null : country;
    }

    /// <summary>
    /// Find a country by its id.
    /// False in case no country correspond, alors send back country as null.
    /// </summary>
    /// <param name="id">example : 8100</param>
    public bool TryById(string id, out CountryBo country)
    {
        if (string.IsNullOrEmpty(id))
        {
            country = null;
            return false;
        }

        if (!_countriesById.ContainsKey(id))
        {
            country = null;
            return false;
        }

        country = _countriesById[id];
        return true;
    }

    /// <summary>
    /// Find a country by its iso2 code.
    /// False in case no country correspond, alors send back country as null.
    /// </summary>
    /// <param name="iso2">example : CH</param>
    public bool TryByIso2(string iso2, out CountryBo country)
    {
        if (string.IsNullOrEmpty(iso2))
        {
            country = null;
            return false;
        }

        if (!_countriesByIso2.ContainsKey(iso2))
        {
            country = null;
            return false;
        }

        country = _countriesByIso2[iso2];
        return true;
    }
}