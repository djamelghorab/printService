// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Register;
using Impression.CantonConfiguration.Interfaces;
using Impression.Enums;
using Impression.Generated.EvotingConfig.V60;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Impression.Business.EvotingConfig.Register;

public class AddressTransformer
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(AddressTransformer));

    private readonly IAddressTransformerConfig _config;
    private readonly ICsvCountryProvider _csvCountryProvider;
    private readonly CsvCourtesyTitlesProvider _csvCourtesyTitlesProvider;
    private readonly Regex _regexDeleteMultiplesSpaces;

    public AddressTransformer(
        IAddressTransformerConfig addressTransformerConfig,
        ICsvCountryProvider csvCountryProvider,
        CsvCourtesyTitlesProvider csvCourtesyTitlesProvider)
    {
        _config = addressTransformerConfig;
        _csvCountryProvider = csvCountryProvider;
        _csvCourtesyTitlesProvider = csvCourtesyTitlesProvider;
        _regexDeleteMultiplesSpaces = new Regex("[ ]{2,}", RegexOptions.Compiled, TimeSpan.FromSeconds(1));
    }

    public VoterBo Transform(VoterBo voter,
        languageType languageOfCorrespondance,
        physicalAddressType address,
        string voterIdentification,
        VoterType voterType)
    {
        if (voter == null)
        {
            return null;
        }

        if (address == null)
        {
            return voter;
        }

        voter.FirstName = string.IsNullOrEmpty(address.firstName) ? string.Empty : address.firstName;
        voter.LastName = string.IsNullOrEmpty(address.lastName) ? string.Empty : address.lastName;
        voter.StreetHouseNumberDwellingNumber = Street(voterIdentification, voterType, address);
        voter.PostOfficeBox = PostOfficeBox(address.postOfficeBoxText,
            address.postOfficeBoxNumberSpecified,
            address.postOfficeBoxNumber);
        voter.ZipCode = string.IsNullOrEmpty(address.zipCode) ? string.Empty : address.zipCode;
        voter.Town = string.IsNullOrEmpty(address.town) ? string.Empty : address.town;
        voter.Country = string.IsNullOrEmpty(address.country) ? string.Empty : address.country;

        voter = ObtainAddresses(voter, voterIdentification, languageOfCorrespondance, address, voterType);

        return voter;
    }

    internal VoterBo ObtainAddresses(VoterBo voter,
        string voterIdentification,
        languageType languageOfCorrespondance,
        physicalAddressType physicalAddress,
        VoterType voterType)
    {
        string[] addresses = [];

        if (physicalAddress != null)
        {
            addresses = GenerateAddresses(languageOfCorrespondance,
                physicalAddress,
                voterIdentification,
                voterType);
        }

        if (addresses.Length < _config.MinimumAddressLinesNumber)
        {
            Logger.Warning(Warning.AddressDisTransformerAddressesLessThanMinimum,
            "voterIdentification : [{0}], minimum : {1}", voterIdentification, _config.MinimumAddressLinesNumber);
        }

        if (addresses.Length > _config.MaximumAddressLinesNumber)
        {
            Logger.Warning(Warning.AddressDisTransformerAddressesMoreThanMaximum,
            "voterIdentification : [{0}], maximum : {1}", voterIdentification, _config.MaximumAddressLinesNumber);
        }

        addresses = addresses.Take(_config.MaximumAddressLinesNumber).ToArray();

        voter.AddressSpace1 = addresses.Length != 0 ? addresses[0] : string.Empty;
        voter.AddressSpace2 = addresses.Length > 1 ? addresses[1] : string.Empty;
        voter.AddressSpace3 = addresses.Length > 2 ? addresses[2] : string.Empty;
        voter.AddressSpace4 = addresses.Length > 3 ? addresses[3] : string.Empty;
        voter.AddressSpace5 = addresses.Length > 4 ? addresses[4] : string.Empty;
        voter.AddressSpace6 = addresses.Length > 5 ? addresses[5] : string.Empty;
        voter.AddressSpace7 = addresses.Length > 6 ? addresses[6] : string.Empty;

        return voter;
    }

    internal string[] GenerateAddresses(languageType languageOfCorrespondance,
        physicalAddressType address, string voterIdentification, VoterType voterType)
    {
        var addresses = new List<string>();

        if (address == null)
        {
            return addresses.ToArray();
        }

        string courtesyTitle = CourtesyTitle(voterIdentification, languageOfCorrespondance.ToString(), address.mrMrs, address.mrMrsSpecified);
        string title = Title(address.title);

        string name;
        if (_config.AddressHasSameLineSirMmeLastNameFirstName)
        {
            name = string.Format("{0} {1} {2} {3}", courtesyTitle, title, address.lastName, address.firstName).Trim();
        }
        else
        {
            addresses.Add(courtesyTitle);
            name = string.Format("{0} {1} {2}", title, address.lastName, address.firstName).Trim();
        }

        name = _regexDeleteMultiplesSpaces.Replace(name, " ");
        addresses.Add(name);
        addresses.AddRange(GetStringArray(address.belowNameLine));

        string street = Street(voterIdentification, voterType, address);
        addresses.Add(street);
        addresses.AddRange(GetStringArray(address.belowStreetLine));

        string postOfficeBox = PostOfficeBox(address.postOfficeBoxText,
            address.postOfficeBoxNumberSpecified,
            address.postOfficeBoxNumber);

        addresses.Add(postOfficeBox);

        addresses.AddRange(GetStringArray(address.belowPostOfficeBoxLine));

        string zipTown = ZipTown(address);
        addresses.Add(zipTown);
        addresses.AddRange(GetStringArray(address.belowTownLine));

        string country = GetCountry(voterIdentification, address.country, voterType);
        addresses.Add(country);
        addresses.AddRange(GetStringArray(address.belowCountryLine));

        addresses = addresses.Where(s => !string.IsNullOrEmpty(s)).ToList();

        return addresses.ToArray();
    }

    internal string CourtesyTitle(string voterIdentification, string languageOfCorrespondance, mrMrsType mrMrsType, bool mrMrsSpecified)
    {
        string result = string.Empty;

        if (!mrMrsSpecified)
        {
            return result;
        }

        string mrMrs = string.Empty;
        switch (mrMrsType)
        {
            case mrMrsType.Item1:
                mrMrs = "1";
                break;
            case mrMrsType.Item2:
                mrMrs = "2";
                break;
            case mrMrsType.Item3:
                mrMrs = "3";
                break;
        }

        if (!_config.AddressHasSirMme)
        {
            return result;
        }

        if (!_csvCourtesyTitlesProvider.TryByLanguageAndMrMrs(languageOfCorrespondance, mrMrs, out result))
        {
            Logger.Warning(Warning.AddressDisTransformerCourtesyTitleNotFound,
                "Voter id : [{0}]",
                voterIdentification);
        }

        return result;
    }

    internal string Title(string title)
    {
        string result = string.Empty;

        if (!_config.AddressHasTitle)
        {
            return result;
        }

        if (!string.IsNullOrEmpty(title))
        {
            result = title;
        }

        return result;
    }

    internal string[] GetStringArray(string[] lines)
    {
        var result = new List<string>();

        if (lines != null)
        {
            foreach (string line in lines)
            {
                result.Add(line);
            }
        }

        return result.ToArray();
    }

    internal string Street(string voterIdentification, VoterType voterType, physicalAddressType address)
    {
        string street;

        if (string.IsNullOrEmpty(address.street))
        {
            Logger.Warning(Warning.AddressDisTransformerStreetIsMissing,
                "Voter ID : [{0}]", voterIdentification);
        }

        //Par défaut le numéro de rue se met après la rue
        bool streetAfterHouseNumber = false;
        string dwellingNumber = null;

        if (voterType != VoterType.SwissResident)
        {
            streetAfterHouseNumber = StreetAfterHouseNumber(voterIdentification, address.country);
        }

        if (address.dwellingNumber != null)
        {
            dwellingNumber = string.Format("/ {0}", address.dwellingNumber);
        }

        street = streetAfterHouseNumber
            ? string.Format("{0} {1} {2}",
                address.houseNumber,
                address.street,
                dwellingNumber)
                .Trim()
            : string.Format("{0} {1} {2}",
                address.street,
                address.houseNumber,
                dwellingNumber)
                .Trim();

        return street;
    }

    internal string PostOfficeBox(string postOfficeBoxText,
        bool postOfficeBoxNumberSpecified,
        uint postOfficeBoxNumber)
    {
        //20171310
        //la propriété postOfficeBoxNumber est de type uint, par conséquent même non renseignée,
        //la valeur est de zéro. Il faut d'abord s'assurer que cette valeur est renseignée via
        //la propriété postOfficeBoxNumberSpecified.
        string sPostOfficeBoxNumber = null;

        if (postOfficeBoxNumberSpecified)
        {
            sPostOfficeBoxNumber = postOfficeBoxNumber.ToString();
        }

        string result = string.Format("{0} {1}",
            postOfficeBoxText, sPostOfficeBoxNumber).Trim();

        return result;
    }

    internal bool StreetAfterHouseNumber(string voterIdentification, string countryIso2)
    {
        if (!string.IsNullOrEmpty(countryIso2)
            && _csvCountryProvider.TryByIso2(countryIso2, out var country))
        {
            return country.HasStreetAfterHouseNumber;
        }
        else
        {
            Logger.Warning(Warning.AddressDisTransformerUnableToUnderstandCodeCountryIso2,
                "voterIdentification : [{0}]", voterIdentification);
            return false;
        }
    }

    internal string ZipTown(physicalAddressType address)
    {
        string zipCode = address.zipCode;
        string town = address.town;
        bool townAfterZip = true;

        if (_csvCountryProvider.TryByIso2(address.country, out var country))
        {
            townAfterZip = country.HasTownAfterZip;
        }

        string result = townAfterZip ?
            string.Format("{0} {1}", zipCode, town).Trim() :
            string.Format("{0} {1}", town, zipCode).Trim();

        return result;
    }

    internal string GetCountry(string voterIdentification, string country, VoterType voterType)
    {
        string countryName = string.Empty;

        if (voterType != VoterType.SwissResident)
        {
            countryName = GetCountryName(voterIdentification, country);
        }

        return countryName;
    }

    internal string GetCountryName(string voterIdentification, string countryIso2)
    {
        if (_csvCountryProvider.TryByIso2(countryIso2, out var country))
        {
            string result = country.Name;
            if (!string.IsNullOrEmpty(result))
            {
                result = result.ToUpper();
            }

            return result;
        }
        else
        {
            Logger.Warning(Warning.AddressDisTransformerUnableToUnderstandCodeCountryIso2,
                "voterIdentification : [{0}]", voterIdentification);
            return string.Empty;
        }
    }
}
