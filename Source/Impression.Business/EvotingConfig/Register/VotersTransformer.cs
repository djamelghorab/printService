using Impression.Bo.EvotingConfig;
using Impression.Bo.EvotingConfig.Register;
using Impression.CantonConfiguration.Interfaces;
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

    private static readonly string VoterIdLogTemplate = "voterIdentification : [{0}]";
    private readonly IElectorTransformerConfig _electorTransformerConfig;
    private readonly DomainOfInfluenceTransformer _domainOfInfluenceTransformer;
    private readonly AddressTransformer _addressTransformer;

    public VotersTransformer(
        IElectorTransformerConfig electorTransformerConfig,
        DomainOfInfluenceTransformer domainOfInfluenceTransformer,
        AddressTransformer addressTransformer)
    {
        _electorTransformerConfig = electorTransformerConfig;
        _domainOfInfluenceTransformer = domainOfInfluenceTransformer;
        _addressTransformer = addressTransformer;
    }

    public List<VoterBo> Transform(EvotingConfigFileBo<configuration> evotingConfigFile)
    {
        var evotingConfigFileConfiguration = evotingConfigFile.Configuration;

        Ensure.IsNotNull(evotingConfigFileConfiguration, Error.ElectorDisTransformerTransformConfigurationNull);
        Ensure.IsNotNull(evotingConfigFileConfiguration.register, Error.ElectorDisTransformerTransformConfigurationRegisterNull);

        Logger.Debug("Transform [contestIdentification: {0}]", evotingConfigFileConfiguration.contest.contestIdentification);

        var evotingConfigFileInfo = new FileInfo(evotingConfigFile.FileName);
        var metadata = new MetadataBo
        {
            EvotingConfigFileName = evotingConfigFileInfo.Name,
            HeaderFileDate = evotingConfigFileConfiguration.header.fileDate.ToString("dd.MM.yyyy"),
            NumberOfEnvelope = evotingConfigFileConfiguration.register.Length
        };

        var voters = new List<VoterBo>();

        int i = 0;
        foreach (var voterType in evotingConfigFileConfiguration.register)
        {
            var voter = Transform(evotingConfigFileConfiguration, voterType, metadata, i++);
            voters.Add(voter);
        }

        return voters;
    }

    private VoterBo Transform(configuration configuration, voterType voterType, MetadataBo metadata, int position)
    {
        var voter = new VoterBo
        {
            Metadata = metadata
        };

        if (voterType == null)
        {
            string fileName = string.Empty;
            if (metadata != null)
            {
                fileName = metadata.EvotingConfigFileName;
            }
            Logger.Warning(Warning.ElectorDisTransformerVoterIsNull,
                "FileName : [{0}]", fileName);
            return voter;
        }

        voter.VoterType = VoterType(voterType.voterIdentification, voterType.voterType1);

        if (voterType.person != null)
        {
            //20180322
            //Après avoir repassé sur des tests unitaires, j'ai remarqué que ça ne sert à rien de tester
            //si voter.person.dateOfBirth est égal ou différent de null car dateOfBirt est de type DateTime
            //et DateTime ne peux pas être null (Contrairement au type DateTime?).
            //Donc ici on veut tester que la dateOfBirth a été spécifié et pour ce faire on peut utiliser la
            //propriété DateTime.MinValue
            voter.DateOfBirth = voterType.person.dateOfBirth != DateTime.MinValue
                ? voterType.person.dateOfBirth.ToString("yyyy")
                : string.Empty;

            voter.LanguageOfCorrespondence = Language(voterType.person.languageOfCorrespondance, voterType.voterIdentification);

            if (voterType.person.municipality != null)
            {
                voter.MunicipalityId = voterType.person.municipality.municipalityId;
                voter.MunicipalityName = voterType.person.municipality.municipalityName;
            }

            if (voterType.person.physicalAddress != null)
            {
                voter = PhysicalAddress(voter,
                    voterType.voterIdentification,
                    voterType.person.languageOfCorrespondance,
                    voterType.person.physicalAddress);
            }
            else
            {
                voter.CourtesyTitle = string.Empty;
                voter.LastNameFirstName = string.Empty;
                voter.ReportLastNameFirstName = string.Empty;
            }
        }

        voter.VoterIdentification = voterType.voterIdentification;

        voter.Authorizations = _domainOfInfluenceTransformer.Transform(configuration.authorizations, voterType.authorization);

        voter.Position = position;

        //20160629
        //URL du site de votation et Empreinte numérique modifiés selon
        //les dernières spécifications
        voter.FingerPrint = _electorTransformerConfig.TextFingerPrint;
        voter.EvotingWebSite = _electorTransformerConfig.TextUrlWebSite;

        voter.DomainsOfInfluence = DomainOfInfluence(configuration.authorizations, voterType.authorization);

        voter.AuthorizationIdentification = voterType.authorization;

        return voter;
    }

    private VoterType VoterType(string voterIdentification, voterTypeType voterType1)
    {
        switch (voterType1)
        {
            case voterTypeType.SWISSABROAD:
                return Bo.EvotingConfig.Register.VoterType.SwissAbroad;
            case voterTypeType.FOREIGNER:
                return Bo.EvotingConfig.Register.VoterType.Foreigner;
            case voterTypeType.SWISSRESIDENT:
                return Bo.EvotingConfig.Register.VoterType.SwissResident;
        }

        Logger.Warning(Warning.VotersTransformerUnknownVoterType,
                VoterIdLogTemplate, voterIdentification);
        return Bo.EvotingConfig.Register.VoterType.Unknown;
    }

    private VoterLanguage Language(languageType languageOfCorrespondence, string voterIdentification)
    {
        switch (languageOfCorrespondence)
        {
            case languageType.de:
                return VoterLanguage.German;
            case languageType.fr:
                return VoterLanguage.French;
            case languageType.it:
                return VoterLanguage.Italian;
            case languageType.rm:
                return VoterLanguage.Romansh;
            default:
                Logger.Error(Error.VotersTransformerLanguageOfCorrespondenceUnknown,
                    VoterIdLogTemplate, voterIdentification);
                return VoterLanguage.Unknown;
        }
    }

    private string LastNameFirstName(string voterIdentification,
        string lastName,
        string firstName,
        string[] belowNameLine)
    {
        if (string.IsNullOrEmpty(lastName) && string.IsNullOrEmpty(firstName))
        {
            Logger.Warning(Warning.ElectorDisTransformerLastNameAndFirstNameAreMissing,
                VoterIdLogTemplate, voterIdentification);
        }
        else if (string.IsNullOrEmpty(lastName))
        {
            Logger.Warning(Warning.ElectorDisTransformerLastNameIsMissing,
                VoterIdLogTemplate, voterIdentification);
        }
        else if (string.IsNullOrEmpty(firstName))
        {
            Logger.Warning(Warning.ElectorDisTransformerFirstNameIsMissing,
                VoterIdLogTemplate, voterIdentification);
        }

        string lastNameFirstName = string.Format("{0} {1}", lastName, firstName).Trim();

        if (string.IsNullOrEmpty(lastNameFirstName))
        {
            if (belowNameLine == null)
            {
                Logger.Warning(Warning.ElectorDisTransformerBelowNameLineIsMissing,
                    VoterIdLogTemplate, voterIdentification);
            }
            else
            {
                lastNameFirstName = string.Join(" ", belowNameLine).Trim();
            }
        }

        return lastNameFirstName;
    }

    private VoterBo PhysicalAddress(VoterBo voter,
        string voterIdentification,
        languageType languageOfCorrespondence,
        physicalAddressType physicalAddress)
    {
        if (physicalAddress == null)
        {
            return voter;
        }

        voter.CourtesyTitle = _addressTransformer.CourtesyTitle(voterIdentification,
            languageOfCorrespondence.ToString(),
            physicalAddress.mrMrs,
            physicalAddress.mrMrsSpecified);

        voter = _addressTransformer.Transform(voter,
                languageOfCorrespondence,
                physicalAddress,
                voterIdentification,
                voter.VoterType);

        voter.LastNameFirstName = LastNameFirstName(voterIdentification,
            physicalAddress.lastName,
            physicalAddress.firstName,
            physicalAddress.belowNameLine);

        voter.ReportLastNameFirstName = voter.LastNameFirstName;

        voter.FrankingArea = FrankingArea(voterIdentification, physicalAddress);

        return voter;
    }

    internal FrankingArea FrankingArea(
        string voterIdentification,
        physicalAddressType physicalAddress)
    {
        var frankingArea = Bo.EvotingConfig.Register.FrankingArea.Unknown;

        if (physicalAddress == null
            || !physicalAddress.frankingAreaSpecified)
        {
            return frankingArea;
        }

        string sFrankingArea = physicalAddress.frankingArea.ToString();

        bool success = Enum.TryParse(sFrankingArea, true, out frankingArea);

        if (!success)
        {
            Logger.Error(Error.ElectorDisTransformerFrankingAreaFailed,
                VoterIdLogTemplate, voterIdentification);
        }

        return frankingArea;
    }

    /// <summary>
    /// Voter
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
    private DomainOfInfluenceBo[] DomainOfInfluence(authorizationType[] authorizationTypes, string voterAuthorization)
    {
        var domainsOfInfluence = new List<DomainOfInfluenceBo>();

        if (authorizationTypes == null)
        {
            return domainsOfInfluence.ToArray();
        }

        foreach (var authorizationType in authorizationTypes)
        {
            if (voterAuthorization == authorizationType.authorizationIdentification)
            {
                var domains = DomainOfInfluence(authorizationType);
                domainsOfInfluence.AddRange(domains);
            }
        }

        return domainsOfInfluence.ToArray();
    }

    private List<DomainOfInfluenceBo> DomainOfInfluence(authorizationType authorizationType)
    {
        var domainsOfInfluence = new List<DomainOfInfluenceBo>();

        foreach (var authorizationObjectType in authorizationType.authorizationObject)
        {
            if (authorizationObjectType != null && authorizationObjectType.domainOfInfluence != null)
            {
                var domainOfInfluence = new DomainOfInfluenceBo()
                {
                    Id = authorizationObjectType.domainOfInfluence.domainOfInfluenceIdentification,
                    Type = authorizationObjectType.domainOfInfluence.domainOfInfluenceType1.ToString(),
                };
                domainsOfInfluence.Add(domainOfInfluence);
            }
        }

        return domainsOfInfluence;
    }
}
