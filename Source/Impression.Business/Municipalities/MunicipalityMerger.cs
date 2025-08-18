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
        VotingCardLayout votingCard,
        Bo.VotingCard.DynamicDataMatrixCode dynamicDataMatrixCode)
    {
        Logger.Info("Merge [Reference: {0}]", votingCard.VoterIdentification);

        // The name of the municipality that appears in the center of the
        // first page of the voting card must be removed only for resident Swiss citizens.
        // Since we want to use a single template, we set the label to string.Empty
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
            votingCard.ReturnMail = string.Empty;
            return;
        }

        MergeSwissAbroad(municipality, votingCard, dynamicDataMatrixCode);
    }

    internal void MergeSwissAbroad(
        Municipality municipality,
        VotingCardLayout votingCard,
        Bo.VotingCard.DynamicDataMatrixCode dynamicDataMatrixCode)
    {
        votingCard.ZipCodeMunicipalityName = municipality.ZipCodeMunicipalityName;
        votingCard.ReturnAddress = TrimText(municipality.ReturnAddress);

        votingCard.OutgoingMailPriorityType = MergeOutgoingMail(municipality.OutgoingMail, votingCard);
        if (!string.IsNullOrEmpty(municipality.ReturnMail))
        {
            votingCard.ReturnMail = string.Format("{0}/{1}", _imageDir, municipality.ReturnMail).FopFilePath();
        }

        MergeDataMatrixCode(municipality.DataMatrixCode, votingCard, dynamicDataMatrixCode);
        MergeFreeTextLines(municipality.FreeTextLines, votingCard);
        MergeEvotingHelpdeskInfoTextLines(municipality.EvotingHelpdeskInfoTextLines, votingCard);

        MergePollingStations(municipality.PollingStations, votingCard);
        MergePollingStationsOpeningHours(municipality.PollingStationsOpeningHours, votingCard);
        votingCard.MunicipalityLanguages = MergeLanguages(municipality);

        // If the <swissabroad> tag is provided, the swissAbroad data is used in the voting card.
        var swissAbroad = municipality.SwissAbroad;

        if (votingCard.VoterType != VoterType.SwissAbroad
            || swissAbroad == null)
        {
            return;
        }

        dynamicDataMatrixCode.IsSwissAbroad = true;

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

        if (!string.IsNullOrEmpty(swissAbroad.ReturnMail))
        {
            votingCard.ReturnMail = string.Format("{0}/{1}", _imageDir, swissAbroad.ReturnMail).FopFilePath();
        }

        if (swissAbroad.DataMatrixCode != null)
        {
            MergeDataMatrixCode(swissAbroad.DataMatrixCode, votingCard, dynamicDataMatrixCode);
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

    internal void MergeDataMatrixCode(
        Generated.MunicipalitiesXml.DataMatrixCode dataMatrixCode,
        VotingCardLayout votingCard,
        DynamicDataMatrixCode dynamicDataMatrixCode)
    {
        votingCard.ImageDataMatrixFileOutgoingMail = string.Empty;
        votingCard.ImageDataMatrixFileReturnMail = string.Empty;

        if (dataMatrixCode == null)
        {
            return;
        }

        if (dataMatrixCode.OutgoingMail != null)
        {
            if (dataMatrixCode.OutgoingMail.Item is StaticDmcSettings staticDataSettings && !string.IsNullOrEmpty(staticDataSettings.FilePath))
            {
                votingCard.ImageDataMatrixFileOutgoingMail = string.Format("{0}/{1}", _imageDir, staticDataSettings.FilePath).FopFilePath();
                votingCard.OutgoingDmcWidth = staticDataSettings.Size ?? "10mm";
            }
            else if (dataMatrixCode.OutgoingMail.Item is DynamicDmcSettings dynamicDmcSettings && !string.IsNullOrEmpty(dynamicDmcSettings.SenderInvoiceReferenceNumber))
            {
                dynamicDataMatrixCode.IsOutGoingMailDynamic = true;
                dynamicDataMatrixCode.OutgoingSenderInvoiceReferenceNumber = dynamicDmcSettings.SenderInvoiceReferenceNumber;
            }
        }

        if (dataMatrixCode.ReturnMail != null)
        {
            if (dataMatrixCode.ReturnMail.Item is StaticDmcSettings staticDataSettings && !string.IsNullOrEmpty(staticDataSettings.FilePath))
            {
                votingCard.ImageDataMatrixFileReturnMail = string.Format("{0}/{1}", _imageDir, staticDataSettings.FilePath).FopFilePath();
                votingCard.ReturnDmcWidth = staticDataSettings.Size ?? "10mm";
            }
            else if (dataMatrixCode.ReturnMail.Item is DynamicDmcSettings dynamicDmcSettings && !string.IsNullOrEmpty(dynamicDmcSettings.SenderInvoiceReferenceNumber))
            {
                dynamicDataMatrixCode.IsReturnMailDynamic = true;
                dynamicDataMatrixCode.ReturnSenderInvoiceReferenceNumber = dynamicDmcSettings.SenderInvoiceReferenceNumber;
            }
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

}
