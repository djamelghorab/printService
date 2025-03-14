// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Register;
using Impression.Bo.VotingCard;
using Impression.Business.Utils.Ext;
using Impression.Contract;
using Impression.Enums;
using Impression.Generated.MunicipalitiesXml;
using System;
using System.Collections.Generic;
using System.Linq;
using PollingStation = Impression.Bo.VotingCard.PollingStation;
using PollingStationsOpeningHours = Impression.Bo.VotingCard.PollingStationsOpeningHours;
using PriorityType = Impression.Bo.VotingCard.PriorityType;
using TextLines = Impression.Bo.VotingCard.TextLines;

namespace Impression.Business.Municipalities;

public class MunicipalityMerger
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(MunicipalityMerger));

    private readonly string _imageDir;
    private readonly MunicipalitySearcher _municipalitySearcher;

    private readonly Dictionary<Language, VoterLanguage> _languageMap = new()
    {
        { Language.de, VoterLanguage.German },
        { Language.fr, VoterLanguage.French },
        { Language.it, VoterLanguage.Italian },
        { Language.rm, VoterLanguage.Romansh }
    };

    public MunicipalityMerger(
        string imageDir,
        MunicipalitySearcher municipalitySearcher)
    {
        _imageDir = imageDir;
        _municipalitySearcher = municipalitySearcher;
    }

    public void Merge(
        Dictionary<string, Municipality> municipalities,
        VotingCardLayout votingCard)
    {
        Logger.Info("Merge [Reference: {0}]", votingCard.VoterIdentification);

        //20170612
        //il faut supprimer le nom de la municipality qui se trouve au centre de la
        //première page du CCC uniquement pour les Suisses résidents.
        //Comme on souhaite disposer d'un seul template, on met le label à string.Empty
        if (votingCard.VoterType == VoterType.SwissResident)
        {
            votingCard.MunicipalityName = string.Empty;
        }

        var municipality = _municipalitySearcher.GetMunicipality(municipalities, votingCard);

        if (municipality == null)
        {
            Logger.Error(Error.MunicipalityMergerMergeMunicipalityNotFound,
                "Reference : {0}, Municipality ID : {1}",
                votingCard.VoterIdentification,
                votingCard.MunicipalityId);

            votingCard.ZipCodeMunicipalityName = string.Empty;
            votingCard.ReturnAddress = string.Empty;
            votingCard.OutgoingMailPriorityType = PriorityType.Unknown;
            votingCard.ReturnMail = ReturnMailType.Unknown;
            return;
        }

        MergeSwissAbroad(municipality, votingCard);
    }

    internal void MergeSwissAbroad(
        Municipality municipality,
        VotingCardLayout votingCard)
    {
        votingCard.ZipCodeMunicipalityName = municipality.ZipCodeMunicipalityName;
        votingCard.ReturnAddress = TrimText(municipality.ReturnAddress);

        votingCard.OutgoingMailPriorityType = MergeOutgoingMail(municipality.OutgoingMail, votingCard);
        votingCard.ReturnMail = Convert(municipality.ReturnMail);

        MergeDatamatrix(municipality.Datamatrix, votingCard);
        MergeFreeTextLines(municipality.FreeTextLines, votingCard);
        MergeEvotingHelpdeskInfoTextLines(municipality.EvotingHelpdeskInfoTextLines, votingCard);

        MergePollingStations(municipality.PollingStations, votingCard);
        MergePollingStationsOpeningHours(municipality.PollingStationsOpeningHours, votingCard);
        votingCard.MunicipalityLanguages = MergeLanguages(municipality);

        //Si le tag <swissabroad> est renseigné, les données du swissAbroad sont utilisées dans la carte de vote.
        var swissAbroad = municipality.SwissAbroad;

        if (votingCard.VoterType != VoterType.SwissAbroad
            || swissAbroad == null)
        {
            return;
        }

        if (!string.IsNullOrEmpty(swissAbroad.ZipCodeMunicipalityName))
        {
            votingCard.ZipCodeMunicipalityName = swissAbroad.ZipCodeMunicipalityName;
        }

        if (!string.IsNullOrEmpty(swissAbroad.ReturnAddress))
        {
            votingCard.ReturnAddress = TrimText(swissAbroad.ReturnAddress);
        }

        if (swissAbroad.OutgoingMail != null)
        {
            votingCard.OutgoingMailPriorityType = MergeOutgoingMail(swissAbroad.OutgoingMail, votingCard);
        }

        if (swissAbroad.ReturnMail != ReturnMail.Unknown)
        {
            votingCard.ReturnMail = Convert(swissAbroad.ReturnMail);
        }

        if (swissAbroad.Datamatrix != null)
        {
            MergeDatamatrix(swissAbroad.Datamatrix, votingCard);
        }
    }

    internal VoterLanguage[] MergeLanguages(Municipality municipality)
    {
        if (municipality.Languages == null)
        {
            return [];
        }

        return municipality.Languages
            .Select(language => _languageMap[language])
            .Distinct()
            .ToArray();
    }

    internal string TrimText(string input)
    {
        return input?.Trim();
    }

    internal void MergeFreeTextLines(
        Generated.MunicipalitiesXml.TextLines[] freeTextLines,
        VotingCardLayout votingCard)
    {
        votingCard.FreeTextLines = MergeTextLines(freeTextLines);
    }

    internal void MergeEvotingHelpdeskInfoTextLines(
        Generated.MunicipalitiesXml.TextLines[] freeTextLines,
        VotingCardLayout votingCard)
    {
        votingCard.EvotingHelpdeskInfoTextLines = MergeTextLines(freeTextLines);
    }

    private TextLines[] MergeTextLines(Generated.MunicipalitiesXml.TextLines[] textLines)
    {
        if (textLines == null)
        {
            return [];
        }

        var result = new TextLines[textLines.Length];

        for (int i = 0; i < textLines.Length; i++)
        {
            var currentFreeTextLine = textLines[i];

            result[i] = new TextLines
            {
                Language = currentFreeTextLine.language ?? string.Empty
            };

            if (currentFreeTextLine.TextLine == null)
            {
                result[i].TextLine = [];
            }
            else
            {
                result[i].TextLine = new string[currentFreeTextLine.TextLine.Length];
                Array.Copy(currentFreeTextLine.TextLine, result[i].TextLine, currentFreeTextLine.TextLine.Length);
            }
        }

        return result;
    }

    internal void MergePollingStations(
        Generated.MunicipalitiesXml.PollingStation[] pollingStations,
        VotingCardLayout votingCard)
    {
        votingCard.PollingStations = MergePollingStations(pollingStations);
    }

    private PollingStation[] MergePollingStations(
        Generated.MunicipalitiesXml.PollingStation[] pollingStations)
    {
        if (pollingStations == null)
        {
            return [];
        }

        var result = new PollingStation[pollingStations.Length];

        for (int i = 0; i < pollingStations.Length; i++)
        {
            var pollingStation = pollingStations[i];

            result[i] = new PollingStation
            {
                Address = pollingStation.Address ?? string.Empty,
                IsAccessibleToPeopleWithReducedMobility = pollingStation.IsAccessibleToPeopleWithReducedMobility,
                AdditionalRemark = pollingStation.AdditionalRemark ?? string.Empty
            };
        }

        return result;
    }

    internal void MergePollingStationsOpeningHours(
        Generated.MunicipalitiesXml.PollingStationsOpeningHours pollingStationsOpeningHours,
        VotingCardLayout votingCard)
    {
        votingCard.PollingStationsOpeningHours = MergePollingStationsOpeningHours(pollingStationsOpeningHours);
    }

    private PollingStationsOpeningHours MergePollingStationsOpeningHours(
        Generated.MunicipalitiesXml.PollingStationsOpeningHours pollingStationsOpeningHours)
    {
        if (pollingStationsOpeningHours == null)
        {
            return null;
        }

        var result = new PollingStationsOpeningHours
        {
            StartDateTimeFormat = pollingStationsOpeningHours.StartDateTimeFormat ?? string.Empty,
            EndDateTimeFormat = pollingStationsOpeningHours.EndDateTimeFormat ?? string.Empty
        };

        return result;
    }

    internal void MergeDatamatrix(Datamatrix datamatrix, VotingCardLayout votingCard)
    {
        votingCard.ImageDatamatrixFileOutgoingMail = string.Empty;
        votingCard.ImageDatamatrixFileReturnMail = string.Empty;

        if (datamatrix == null)
        {
            return;
        }

        if (!string.IsNullOrEmpty(datamatrix.FileOutgoingMail))
        {
            votingCard.ImageDatamatrixFileOutgoingMail = string.Format("{0}/{1}", _imageDir, datamatrix.FileOutgoingMail).FopFilePath();
        }

        if (!string.IsNullOrEmpty(datamatrix.FileReturnMail))
        {
            votingCard.ImageDatamatrixFileReturnMail = string.Format("{0}/{1}", _imageDir, datamatrix.FileReturnMail).FopFilePath();
        }
    }

    internal PriorityType MergeOutgoingMail(
        OutgoingMail outgoingMail,
        VotingCardLayout votingCard)
    {
        var result = PriorityType.Unknown;

        if (outgoingMail == null
            || outgoingMail.Items == null
            || outgoingMail.Items.Length == 0)
        {
            return result;
        }

        if (outgoingMail.Items[0].GetType() == typeof(Generated.MunicipalitiesXml.FrankingArea))
        {
            if (votingCard.FrankingArea != Bo.EvotingConfig.Register.FrankingArea.Unknown)
            {
                var frankingAreas = outgoingMail.Items.OfType<Generated.MunicipalitiesXml.FrankingArea>().ToArray();
                result = MergeFrankingArea(frankingAreas, votingCard.FrankingArea);
            }
            else
            {
                Logger.Error(Error.MunicipalityMergerMergeOutgoingMailPriorityDataDoesNotContainFrankingArea,
                    "Reference : {0}", votingCard.VoterIdentification);
            }
        }
        else if (outgoingMail.Items[0] is Generated.MunicipalitiesXml.PriorityType priority)
        {
            result = Convert(priority);
        }

        if (result == PriorityType.Unknown)
        {
            Logger.Warning(Warning.MunicipalityMergerMergeOutgoingMailPriorityUnknownOutgoingMailPriority,
                        "Reference : {0}", votingCard.VoterIdentification);
        }

        return result;
    }

    private PriorityType MergeFrankingArea(
        Generated.MunicipalitiesXml.FrankingArea[] frankingAreas,
        Bo.EvotingConfig.Register.FrankingArea evotingConfigArea)
    {
        if (frankingAreas == null)
        {
            return PriorityType.Unknown;
        }

        bool success = Enum.TryParse(evotingConfigArea.ToString(), true, out Area parsedVotingCardArea);
        Ensure.IsTrue(success, Error.MunicipalityMergerFrankingAreaParseFrankingAreaEnumFailed);

        foreach (var frankingArea in frankingAreas)
        {
            if (frankingArea.Area == null)
            {
                continue;
            }

            foreach (var area in frankingArea.Area)
            {
                if (area == parsedVotingCardArea)
                {
                    return Convert(frankingArea.PriorityType);
                }
            }
        }

        return PriorityType.Unknown;
    }

    private PriorityType Convert(Generated.MunicipalitiesXml.PriorityType outgoingPriority)
    {
        bool success = Enum.TryParse<PriorityType>(outgoingPriority.ToString(), true, out var result);

        if (!success)
        {
            Logger.Warning(Warning.MunicipalityMergerConvertPriorityFailed,
                "PriorityType Aller : [{0}]", outgoingPriority.ToString());
        }

        return result;
    }

    internal ReturnMailType Convert(Generated.MunicipalitiesXml.ReturnMail returnPriority)
    {
        bool success = Enum.TryParse(returnPriority.ToString(), true, out ReturnMailType result);

        if (!success)
        {
            Logger.Warning(Warning.MunicipalityMergerConvertPriorityFailed,
                "PriorityType Retour : [{0}]", returnPriority.ToString());
        }

        return result;
    }
}
