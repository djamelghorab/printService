using Impression.Bo.EvotingConfig;
using Impression.Bo.EvotingConfig.Register;
using Impression.Business.Configuration.Interfaces;
using Impression.Contract;
using Impression.Enums;
using Impression.Generated.EvotingConfig.V60;
using System;
using System.Collections.Generic;
using System.IO;

namespace Impression.Business.EvotingConfig.Register;

public class VotersTransformer
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(VotersTransformer));

    private readonly IElecteurTransformerConfig _config;
    private readonly DomainOfInfluenceTransformer _droitTransformer;
    private readonly AddressTransformer _adresseTransformer;

    public VotersTransformer(
        IElecteurTransformerConfig electeurGravityTransformerConfig,
        DomainOfInfluenceTransformer droitTransformer,
        AddressTransformer adresseTransformer)
    {
        _config = electeurGravityTransformerConfig;
        _droitTransformer = droitTransformer;
        _adresseTransformer = adresseTransformer;
    }

    public List<VoterBo> Transform(EvotingConfigFile<configuration> evotingConfigFile)
    {
        var configuration = evotingConfigFile.configuration;

        Ensure.IsNotNull(configuration, ErrorEnum.ElecteurGravityTransformerTransformConfigurationNull);
        Ensure.IsNotNull(configuration.register, ErrorEnum.ElecteurGravityTransformerTransformConfigurationRegisterNull);

        Logger.Debug("Transform [contestIdentification: {0}]", configuration.contest.contestIdentification);

        var fileinfo = new FileInfo(evotingConfigFile.FileName);
        var meta = new MetadataBo
        {
            FI10NomFichier = fileinfo.Name,
            VO11DateScrutin = configuration.header.fileDate.ToString("dd.MM.yyyy")
        };

        meta.NombreEnveloppe = configuration.register.Length;

        meta.NoCommune = "2294"; //?

        var electeurs = new List<VoterBo>();

        int i = 0;
        foreach (var voter in configuration.register)
        {
            var electeur = Transform(configuration, voter, meta, i++);
            electeurs.Add(electeur);
        }

        return electeurs;
    }

    private VoterBo Transform(configuration configuration, voterType voter, MetadataBo meta, int position)
    {
        var electeur = new VoterBo
        {
            Metadata = meta
        };

        if (voter == null)
        {
            string nomFichier = string.Empty;
            if (meta != null)
            {
                nomFichier = meta.FI10NomFichier;
            }
            Logger.Warning(WarningEnum.ElecteurGravityTransformerVoterIsNull,
                "NomFichier : [{0}]", nomFichier);
            return electeur;
        }

        electeur.TypeElecteur = TypeElecteur(voter.voterIdentification, voter.voterType1);

        if (voter.person != null)
        {
            //20180322
            //Après avoir repassé sur des tests unitaires, j'ai remarqué que ça ne sert à rien de tester
            //si voter.person.dateOfBirth est égal ou différent de null car dateOfBirt est de type DateTime
            //et DateTime ne peux pas être null (Contrairement au type DateTime?).
            //Donc ici on veut tester que la dateOfBirth a été spécifié et pour ce faire on peut utiliser la
            //propriété DateTime.MinValue
            electeur.AnneeDeNaissance = voter.person.dateOfBirth != DateTime.MinValue
                ? voter.person.dateOfBirth.ToString("yyyy")
                : string.Empty;

            electeur.Langue = Langue(voter.person.languageOfCorrespondance, voter.voterIdentification);

            if (voter.person.municipality != null)
            {
                electeur.NoOfsCommune = voter.person.municipality.municipalityId;
                electeur.Ville2 = voter.person.municipality.municipalityName;
            }

            if (voter.person.physicalAddress != null)
            {
                electeur = PhysicalAddress(electeur,
                    voter.voterIdentification,
                    voter.person.languageOfCorrespondance,
                    voter.person.physicalAddress);
            }
            else
            {
                electeur.Exp1Civilite = string.Empty;
                electeur.NomPrenom = string.Empty;
                electeur.ReportNomPrenom = string.Empty;
            }
        }

        electeur.VoterIdentification = voter.voterIdentification;
        electeur.RefElecteur = voter.voterIdentification;
        electeur.RefElecteurFribourg = voter.voterIdentification;

        electeur.Droit = _droitTransformer.Transform(configuration.authorizations, voter.authorization);

        electeur.Position = position;

        //20160629
        //URL du site de votation et Empreinte numérique modifiés selon
        //les dernières spécifications
        electeur.Finger = _config.TextFingerPrint;
        electeur.Vote = _config.TextUrlWebSite;

        electeur.DomaineDInfluence = DomainOfInfluence(configuration.authorizations, voter.authorization);

        electeur.AuthorizationIdentification = voter.authorization;

        return electeur;
    }

    private VoterType TypeElecteur(string voterIdentification, voterTypeType voterType1)
    {
        switch (voterType1)
        {
            case voterTypeType.SWISSABROAD:
                return VoterType.SuisseEtranger;
            case voterTypeType.FOREIGNER:
                return VoterType.Etranger;
            case voterTypeType.SWISSRESIDENT:
                return VoterType.SuisseResident;
        }

        Logger.Warning(WarningEnum.ElecteurGravityTransformerUnknownTypeElecteur,
                "voterIdentification : [{0}]", voterIdentification);
        return VoterType.Unknown;
    }

    private LangueEnum Langue(languageType languageOfCorrespondance, string voterIdentification)
    {
        if (languageOfCorrespondance == languageType.de)
        {
            return LangueEnum.Allemand;
        }

        if (languageOfCorrespondance == languageType.fr)
        {
            return LangueEnum.Francais;
        }

        if (languageOfCorrespondance == languageType.it)
        {
            return LangueEnum.Italien;
        }

        Logger.Warning(WarningEnum.ElecteurGravityTransformerLangRomanchHasBeenReplacedByFrancais,
                "voterIdentification : [{0}]", voterIdentification);
        return LangueEnum.Francais;
    }

    private string NomPrenom(string voterIdentification,
        string lastName,
        string firstName,
        string[] belowNameLine)
    {
        if (string.IsNullOrEmpty(lastName) && string.IsNullOrEmpty(firstName))
        {
            Logger.Warning(WarningEnum.ElecteurGravityTransformerLastNameAndFirstNameAreMissing,
                "Voter ID : [{0}]", voterIdentification);
        }
        else if (string.IsNullOrEmpty(lastName))
        {
            Logger.Warning(WarningEnum.ElecteurGravityTransformerLastNameIsMissing,
                "Voter ID : [{0}]", voterIdentification);
        }
        else if (string.IsNullOrEmpty(firstName))
        {
            Logger.Warning(WarningEnum.ElecteurGravityTransformerFirstNameIsMissing,
                "Voter ID : [{0}]", voterIdentification);
        }

        string nomprenom = string.Format("{0} {1}", lastName, firstName).Trim();

        if (string.IsNullOrEmpty(nomprenom))
        {
            if (belowNameLine == null)
            {
                Logger.Warning(WarningEnum.ElecteurGravityTransformerBelowNameLineIsMissing,
                    "Voter ID : [{0}]", voterIdentification);
            }
            else
            {
                nomprenom = string.Join(" ", belowNameLine).Trim();
            }
        }

        return nomprenom;
    }

    private VoterBo PhysicalAddress(VoterBo electeur,
        string voterIdentification,
        languageType languageOfCorrespondance,
        physicalAddressType physicalAddress)
    {
        if (physicalAddress == null)
        {
            return electeur;
        }

        electeur.Exp1Civilite = _adresseTransformer.CourtesyTitle(voterIdentification,
            languageOfCorrespondance.ToString(),
            physicalAddress.mrMrs,
            physicalAddress.mrMrsSpecified);

        electeur = _adresseTransformer.Transform(electeur,
                languageOfCorrespondance,
                physicalAddress,
                voterIdentification,
                electeur.TypeElecteur);

        electeur.NomPrenom = NomPrenom(voterIdentification,
            physicalAddress.lastName,
            physicalAddress.firstName,
            physicalAddress.belowNameLine);

        electeur.ReportNomPrenom = electeur.NomPrenom;

        electeur.FrankingArea = FrankingArea(voterIdentification, physicalAddress);

        return electeur;
    }

    internal FrankingArea FrankingArea(string voterIdentification,
        physicalAddressType physicalAddress)
    {
        var result = Bo.EvotingConfig.Register.FrankingArea.Unknown;

        if (physicalAddress == null
            || !physicalAddress.frankingAreaSpecified)
        {
            return result;
        }

        string sFrankingArea = physicalAddress.frankingArea.ToString();

        bool succeed = Enum.TryParse(sFrankingArea, true, out result);

        if (!succeed)
        {
            Logger.Error(ErrorEnum.ElecteurGravityTransformerFrankingAreaFailed,
                "Voter id : [{0}]", voterIdentification);
        }

        return result;
    }

    /// <summary>
    /// Voter (Electeur)
    ///    AuthorizationID (1)
    /// 
    ///         | 1
    ///         |
    ///         | 1
    /// 
    ///  Authorization (droits)
    ///     AuthoritationID     (1)
    ///     AuthorizationObject (N)
    ///        DomainInfluence  (1) 
    /// 
    ///         | 1
    ///         |
    ///         | N
    /// 
    ///  Vote (votation / election)
    ///     DomainInfluence (1)
    /// </summary>
    private DomainOfInfluenceBo[] DomainOfInfluence(authorizationType[] authorizations, string voterAuthorization)
    {
        var result = new List<DomainOfInfluenceBo>();

        if (authorizations == null)
        {
            return result.ToArray();
        }

        foreach (var auth in authorizations)
        {
            if (voterAuthorization == auth.authorizationIdentification)
            {
                var domains = DomainOfInfluence(auth);
                result.AddRange(domains);
            }
        }

        return result.ToArray();
    }

    private List<DomainOfInfluenceBo> DomainOfInfluence(authorizationType auth)
    {
        var result = new List<DomainOfInfluenceBo>();

        foreach (var ob in auth.authorizationObject)
        {
            if (ob != null && ob.domainOfInfluence != null)
            {
                var d = new DomainOfInfluenceBo()
                {
                    Id = ob.domainOfInfluence.domainOfInfluenceIdentification,
                    Type = ob.domainOfInfluence.domainOfInfluenceType1.ToString(),
                };
                result.Add(d);
            }
        }

        return result;
    }
}
