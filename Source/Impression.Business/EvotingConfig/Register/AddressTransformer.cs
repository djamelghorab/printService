using Impression.Bo.EvotingConfig.Register;
using Impression.Business.Configuration.Interfaces;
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

    private readonly IAdresseTransformerConfig _config;
    private readonly ICsvCountryProvider _csvCountryProvider;
    private readonly CsvPolitessesProvider _csvPolitessesProvider;
    private readonly Regex _regexSupprimeMultiplesEspaces;

    public AddressTransformer(
        IAdresseTransformerConfig config,
        ICsvCountryProvider csvCountryProvider,
        CsvPolitessesProvider csvPolitessesProvider)
    {
        _config = config;
        _csvCountryProvider = csvCountryProvider;
        _csvPolitessesProvider = csvPolitessesProvider;
        _regexSupprimeMultiplesEspaces = new Regex("[ ]{2,}", RegexOptions.Compiled);
    }

    public VoterBo Transform(VoterBo electeur,
        languageType languageOfCorrespondance,
        physicalAddressType address,
        string voterIdentification,
        VoterType typeElecteur)
    {
        if (electeur == null)
        {
            return null;
        }

        if (address == null)
        {
            return electeur;
        }

        electeur.FirstName = string.IsNullOrEmpty(address.firstName) ? string.Empty : address.firstName;
        electeur.LastName = string.IsNullOrEmpty(address.lastName) ? string.Empty : address.lastName;
        electeur.StreetHouseNumberDwellingNumber = Street(voterIdentification, typeElecteur, address);
        electeur.PostOfficeBox = PostOfficeBox(address.postOfficeBoxText,
            address.postOfficeBoxNumberSpecified,
            address.postOfficeBoxNumber);
        electeur.ZipCode = string.IsNullOrEmpty(address.zipCode) ? string.Empty : address.zipCode;
        electeur.Town = string.IsNullOrEmpty(address.town) ? string.Empty : address.town;
        electeur.Country = string.IsNullOrEmpty(address.country) ? string.Empty : address.country;

        electeur = ObtainAdresses(electeur, voterIdentification, languageOfCorrespondance, address, typeElecteur);

        return electeur;
    }

    internal VoterBo ObtainAdresses(VoterBo electeur,
        string voterIdentification,
        languageType languageOfCorrespondance,
        physicalAddressType physicalAddress,
        VoterType typeElecteur)
    {
        string[] adresses = Array.Empty<string>();

        if (physicalAddress != null)
        {
            adresses = GenerateAdresses(languageOfCorrespondance,
                physicalAddress,
                voterIdentification,
                typeElecteur);
        }

        if (adresses.Length < _config.AdresseNbLignesMinimum)
        {
            Logger.Warning(WarningEnum.AdresseGravityTransformerAdressesLessThanMinimum,
            "voterIdentification : [{0}], minimum : {1}", voterIdentification, _config.AdresseNbLignesMinimum);
        }

        if (adresses.Length > _config.AdresseNbLignesMaximum)
        {
            Logger.Warning(WarningEnum.AdresseGravityTransformerAdressesMoreThanMaximum,
            "voterIdentification : [{0}], maximum : {1}", voterIdentification, _config.AdresseNbLignesMaximum);
        }

        adresses = adresses.Take(_config.AdresseNbLignesMaximum).ToArray();

        electeur.Adresse1 = adresses.Any() ? adresses[0] : string.Empty;
        electeur.Adresse2 = adresses.Length > 1 ? adresses[1] : string.Empty;
        electeur.Adresse3 = adresses.Length > 2 ? adresses[2] : string.Empty;
        electeur.Adresse4 = adresses.Length > 3 ? adresses[3] : string.Empty;
        electeur.Adresse5 = adresses.Length > 4 ? adresses[4] : string.Empty;
        electeur.Adresse6 = adresses.Length > 5 ? adresses[5] : string.Empty;
        electeur.Adresse7 = adresses.Length > 6 ? adresses[6] : string.Empty;

        return electeur;
    }

    internal string[] GenerateAdresses(languageType languageOfCorrespondance,
        physicalAddressType address, string voterIdentification, VoterType typeElecteur)
    {
        var adresses = new List<string>();

        if (address == null)
        {
            return adresses.ToArray();
        }

        string politesse = CourtesyTitle(voterIdentification, languageOfCorrespondance.ToString(), address.mrMrs, address.mrMrsSpecified);
        string title = Title(address.title);

        string name;
        if (_config.AdresseMrMrsMemeLigneNomPrenom)
        {
            name = string.Format("{0} {1} {2} {3}", politesse, title, address.lastName, address.firstName).Trim();
        }
        else
        {
            adresses.Add(politesse);
            name = string.Format("{0} {1} {2}", title, address.lastName, address.firstName).Trim();
        }

        name = _regexSupprimeMultiplesEspaces.Replace(name, " ");
        adresses.Add(name);
        adresses.AddRange(GetStringArray(address.belowNameLine));

        string street = Street(voterIdentification, typeElecteur, address);
        adresses.Add(street);
        adresses.AddRange(GetStringArray(address.belowStreetLine));

        string postOfficeBox = PostOfficeBox(address.postOfficeBoxText,
            address.postOfficeBoxNumberSpecified,
            address.postOfficeBoxNumber);

        adresses.Add(postOfficeBox);

        adresses.AddRange(GetStringArray(address.belowPostOfficeBoxLine));

        string town = ZipTown(address);
        adresses.Add(town);
        adresses.AddRange(GetStringArray(address.belowTownLine));

        string country = GetCountry(voterIdentification, address.country, typeElecteur);
        adresses.Add(country);
        adresses.AddRange(GetStringArray(address.belowCountryLine));

        adresses = adresses.Where(s => !string.IsNullOrEmpty(s)).ToList();

        return adresses.ToArray();
    }

    internal string CourtesyTitle(string voterIdentification, string languageOfCorrespondance, mrMrsType mrMrsEnum, bool mrMrsSpecified)
    {
        string result = string.Empty;

        if (!mrMrsSpecified)
        {
            return result;
        }

        string mrMrs = string.Empty;
        switch (mrMrsEnum)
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

        if (!_config.AdresseMrMrsPresent)
        {
            return result;
        }

        if (!_csvPolitessesProvider.TryByLanguageAndMrMrs(languageOfCorrespondance, mrMrs, out result))
        {
            Logger.Warning(WarningEnum.AdresseGravityTransformerCourtesyTitleNotFound,
                "Voter id : [{0}]",
                voterIdentification);
        }

        return result;
    }

    internal string Title(string title)
    {
        string result = string.Empty;

        if (!_config.AdresseTitlePresent)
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

    internal string Street(string voterIdentification, VoterType typeElecteur, physicalAddressType address)
    {
        string street;

        if (string.IsNullOrEmpty(address.street))
        {
            Logger.Warning(WarningEnum.AdresseGravityTransformerStreetIsMissing,
                "Voter ID : [{0}]", voterIdentification);
        }

        //Par défaut le numéro de rue se met après la rue
        bool streetAfterHouseNumber = false;
        string dwellingNumber = null;

        if (typeElecteur != VoterType.SuisseResident)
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
            return country.NumberStreet;
        }
        else
        {
            Logger.Warning(WarningEnum.AdresseGravityTransformerUnableToUnderstandCodeCountryIso2,
                "IdElecteur : [{0}]", voterIdentification);
            return false;
        }
    }

    internal string ZipTown(physicalAddressType adress)
    {
        string zipCode = adress.zipCode;
        string town = adress.town;
        var zipTownEnum = Bo.EvotingConfig.Register.ZipTown.SameLineZipTown;

        if (_csvCountryProvider.TryByIso2(adress.country, out var country))
        {
            zipTownEnum = country.ZipTown;
        }

        string result;
        switch (zipTownEnum)
        {
            case Bo.EvotingConfig.Register.ZipTown.SameLineTownZip:
                result = string.Format("{0} {1}", town, zipCode).Trim();
                break;
            default:
                result = string.Format("{0} {1}", zipCode, town).Trim();
                break;
        }

        return result;
    }

    internal string GetCountry(string voterIdentification, string country, VoterType typeElecteur)
    {
        string countryName = string.Empty;

        if (typeElecteur != VoterType.SuisseResident)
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
            Logger.Warning(WarningEnum.AdresseGravityTransformerUnableToUnderstandCodeCountryIso2,
                "IdElecteur : [{0}]", voterIdentification);
            return string.Empty;
        }
    }
}
