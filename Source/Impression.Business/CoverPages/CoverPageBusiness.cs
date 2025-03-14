// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.VotingCard;
using Impression.CantonConfiguration.Interfaces;
using System;

namespace Impression.Business.CoverPages;

public class CoverPageBusiness
{
    private readonly ICoverPageConfig _coverPageConfig;

    public CoverPageBusiness(ICoverPageConfig coverPageConfig)
    {
        _coverPageConfig = coverPageConfig;
    }

    public CoverPage CreateCoverPage(VotingCardLayout votingCardLayout)
    {
        string evotingConfigFileName = votingCardLayout.EvotingConfigFileName.Replace(".xml", "");
        string date = string.Format("{0:dd.MM.yyyy}", DateTime.Now);
        string time = string.Format("{0:HH:mm}", DateTime.Now);

        // 15012015
        // On veut le nombre total de pages par électeur
        // Le code qui suit est temporaire et doit être remplacé par une version 
        // capable de compter le nombre de page dans le fichier ps/pdf généré
        string numberOfPages = votingCardLayout.NumberOfEnvelope.ToString();
        string numberOfEnvelope = votingCardLayout.NumberOfEnvelope.ToString();

        return new CoverPage
        {
            // 15012015
            // Affranchissement A ou B selon le premier électeur,
            // tous les électeurs dans un même fichier possédant le même.
            Postage = votingCardLayout.OutgoingMailPriorityType.ToString(),
            Application = _coverPageConfig.CoverApplication,
            ApplicationKern = _coverPageConfig.CoverApplicationKern,
            BannerBeginning1 = _coverPageConfig.CoverBannerBeginning1,
            BannerBeginning2 = _coverPageConfig.CoverBannerBeginning2,
            BannerEnding = _coverPageConfig.CoverBannerEnding,
            Comment = _coverPageConfig.CoverComment,
            ProductionDate = date,
            ProductionHour = time,
            DeliveryDay = _coverPageConfig.CoverDeliveryDay,
            Media = _coverPageConfig.CoverMedia,
            EnvelopeStuffing = _coverPageConfig.CoverEnvelopeStuffing,
            NumberOfCopies = _coverPageConfig.CoverNumberOfCopies,
            NumberOfPages = numberOfPages,
            EvotingConfigFileName = evotingConfigFileName,
            NumberOfEnvelope = numberOfEnvelope,
            Processing = _coverPageConfig.CoverProcessing,
            EnvelopeType = _coverPageConfig.CoverEnvelopeType,
            PrintingType = _coverPageConfig.CoverPrintingType,
        };
    }
}
