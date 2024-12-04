using Impression.Bo.CarteVote;
using Impression.Bo.EvotingConfig.Register;
using Impression.Business.Utils.Ext;
using Impression.Contract;
using Impression.Enums;
using Impression.Generated.CommunesXml;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Impression.Business.Communes;

public class CommuneMerger
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(CommuneMerger));

    private readonly string _imageDir;
    private readonly CommuneSearcher _communeSearcher;

    public CommuneMerger(string imageDir, CommuneSearcher communeSearcher)
    {
        _imageDir = imageDir;
        _communeSearcher = communeSearcher;
    }

    public void Merge(Dictionary<string, Commune> communes,
        CarteVote carteVote)
    {
        Logger.Info("Merge [Reference: {0}]", carteVote.Reference);

        //20170612
        //il faut supprimer le nom de la commune qui se trouve au centre de la
        //première page du CCC uniquement pour les Suisses résidents.
        //Comme on souhaite disposer d'un seul template, on met le label à string.Empty
        if (carteVote.TypeElecteur == VoterType.SuisseResident)
        {
            carteVote.CommuneDe = string.Empty;
        }

        var commune = _communeSearcher.GetCommune(communes, carteVote);

        if (commune == null)
        {
            Logger.Error(ErrorEnum.CommuneMergerMergeCommuneNotFound,
                "Reference : {0}, Num commune OFS : {1}",
                carteVote.Reference,
                carteVote.NoOfsCommune);

            carteVote.PpNpa = string.Empty;
            carteVote.AdresseDeRetour = string.Empty;
            carteVote.PrioriteAller = PrioriteAllerEnum.Unknown;
            carteVote.PrioriteRetour = PrioriteRetourEnum.Unknown;
            return;
        }

        MergeSwissAbroad(commune, carteVote);
    }

    internal void MergeSwissAbroad(Commune commune, CarteVote carteVote)
    {
        carteVote.PpNpa = commune.PP;
        carteVote.AdresseDeRetour = commune.AdresseRetour;

        carteVote.PrioriteAller = MergePrioriteAller(commune.PrioriteAller, carteVote);
        carteVote.PrioriteRetour = Convert(commune.PrioriteRetour);

        MergeDatamatrix(commune.Datamatrix, carteVote);
        MergeFreeTextLines(commune.FreeTextLines, carteVote);
        MergeEvotingHelpdeskInfoTextLines(commune.EvotingHelpdeskInfoTextLines, carteVote);

        MergeBureauxDeVote(commune.BureauxDeVote, carteVote);
        MergeBureauxDeVoteHorairesOuverture(commune.BureauxDeVoteHorairesOuverture, carteVote);

        //Si le tag <swissabroad> est renseigné, les données du swissAbroad sont utilisées dans la carte de vote.
        var swissAbroad = commune.SwissAbroad;

        if (carteVote.TypeElecteur != VoterType.SuisseEtranger
            || swissAbroad == null)
        {
            return;
        }

        if (!string.IsNullOrEmpty(swissAbroad.PP))
        {
            carteVote.PpNpa = swissAbroad.PP;
        }

        if (!string.IsNullOrEmpty(swissAbroad.AdresseRetour))
        {
            carteVote.AdresseDeRetour = swissAbroad.AdresseRetour;
        }

        if (swissAbroad.PrioriteAller != null)
        {
            carteVote.PrioriteAller = MergePrioriteAller(swissAbroad.PrioriteAller, carteVote);
        }

        if (swissAbroad.PrioriteRetour != PrioriteRetour.Unknown)
        {
            carteVote.PrioriteRetour = Convert(swissAbroad.PrioriteRetour);
        }

        if (swissAbroad.Datamatrix != null)
        {
            MergeDatamatrix(swissAbroad.Datamatrix, carteVote);
        }
    }

    internal void MergeFreeTextLines(Generated.CommunesXml.TextLines[] freeTextLines, CarteVote carteVote)
    {
        carteVote.FreeTextLines = MergeTextLines(freeTextLines);
    }

    internal void MergeEvotingHelpdeskInfoTextLines(Generated.CommunesXml.TextLines[] freeTextLines, CarteVote carteVote)
    {
        carteVote.EvotingHelpdeskInfoTextLines = MergeTextLines(freeTextLines);
    }

    private Bo.CarteVote.TextLines[] MergeTextLines(Generated.CommunesXml.TextLines[] textLines)
    {
        if (textLines == null)
        {
            return null;
        }

        var result = new Bo.CarteVote.TextLines[textLines.Length];

        for (int i = 0; i < textLines.Length; i++)
        {
            var currentFreeTextLine = textLines[i];

            result[i] = new Bo.CarteVote.TextLines
            {
                Language = currentFreeTextLine.language ?? string.Empty
            };

            if (currentFreeTextLine.TextLine == null)
            {
                result[i].TextLine = Array.Empty<string>();
            }
            else
            {
                result[i].TextLine = new string[currentFreeTextLine.TextLine.Length];
                Array.Copy(currentFreeTextLine.TextLine, result[i].TextLine, currentFreeTextLine.TextLine.Length);
            }
        }

        return result;
    }

    internal void MergeBureauxDeVote(Generated.CommunesXml.BureauDeVote[] bureauxDeVote, CarteVote carteVote)
    {
        carteVote.BureauxDeVotes = MergeBureauxDeVote(bureauxDeVote);
    }

    private Bo.CarteVote.BureauDeVote[] MergeBureauxDeVote(Generated.CommunesXml.BureauDeVote[] bureauxDeVote)
    {
        if (bureauxDeVote == null)
        {
            return null;
        }

        var result = new Bo.CarteVote.BureauDeVote[bureauxDeVote.Length];

        for (int i = 0; i < bureauxDeVote.Length; i++)
        {
            var bureauDeVote = bureauxDeVote[i];

            result[i] = new Bo.CarteVote.BureauDeVote
            {
                Adresse = bureauDeVote.Adresse ?? string.Empty,

                EstAccessiblePersonneMobiliteReduite = bureauDeVote.EstAccessiblePersonneMobiliteReduite,

                Remarque = bureauDeVote.Remarque ?? string.Empty
            };
        }

        return result;
    }

    internal void MergeBureauxDeVoteHorairesOuverture(
        Generated.CommunesXml.BureauxDeVoteHorairesOuverture bureauxDeVoteHorairesOuverture,
        CarteVote carteVote)
    {
        carteVote.BureauxDeVoteHorairesOuverture = MergeBureauxDeVoteHorairesOuverture(bureauxDeVoteHorairesOuverture);
    }

    private Bo.CarteVote.BureauxDeVoteHorairesOuverture MergeBureauxDeVoteHorairesOuverture(
        Generated.CommunesXml.BureauxDeVoteHorairesOuverture bureauxDeVoteHorairesOuverture)
    {
        if (bureauxDeVoteHorairesOuverture == null)
        {
            return null;
        }

        var result = new Bo.CarteVote.BureauxDeVoteHorairesOuverture
        {
            FormatDateDebut = bureauxDeVoteHorairesOuverture.FormatDateDebut ?? string.Empty,

            FormatDateFin = bureauxDeVoteHorairesOuverture.FormatDateFin ?? string.Empty
        };

        return result;
    }

    internal void MergeDatamatrix(Datamatrix datamatrix, CarteVote carteVote)
    {
        carteVote.ImageDatamatrixAller = string.Empty;
        carteVote.ImageDatamatrixRetour = string.Empty;

        if (datamatrix == null)
        {
            return;
        }

        if (!string.IsNullOrEmpty(datamatrix.FileAller))
        {
            carteVote.ImageDatamatrixAller = string.Format("{0}/{1}", _imageDir, datamatrix.FileAller).FopFilePath();
        }

        if (!string.IsNullOrEmpty(datamatrix.FileRetour))
        {
            carteVote.ImageDatamatrixRetour = string.Format("{0}/{1}", _imageDir, datamatrix.FileRetour).FopFilePath();
        }
    }

    internal PrioriteAllerEnum MergePrioriteAller(PrioriteAller prioriteAller, CarteVote carteVote)
    {
        var result = PrioriteAllerEnum.Unknown;

        if (prioriteAller == null
            || prioriteAller.Items == null
            || prioriteAller.Items.Length == 0)
        {
            return result;
        }

        if (prioriteAller.Items[0].GetType() == typeof(Generated.CommunesXml.FrankingArea))
        {
            if (carteVote.FrankingArea != Bo.EvotingConfig.Register.FrankingArea.Unknown)
            {
                var frankingAreas = prioriteAller.Items.OfType<Generated.CommunesXml.FrankingArea>().ToArray();
                result = MergeFrankingArea(frankingAreas, carteVote.FrankingArea);
            }
            else
            {
                Logger.Error(ErrorEnum.CommuneMergerMergePrioriteAllerDataDoesNotContainFrankingArea,
                    "Reference : {0}", carteVote.Reference);
            }
        }
        else if (prioriteAller.Items[0] is Priorite priorite)
        {
            result = Convert(priorite);
        }

        if (result == PrioriteAllerEnum.Unknown)
        {
            Logger.Warning(WarningEnum.CommuneMergerMergePrioriteAllerPrioriteAllerUnknown,
                        "Reference : {0}", carteVote.Reference);
        }

        return result;
    }

    private PrioriteAllerEnum MergeFrankingArea(Generated.CommunesXml.FrankingArea[] frankingAreas, Bo.EvotingConfig.Register.FrankingArea carteVoteArea)
    {
        if (frankingAreas == null)
        {
            return PrioriteAllerEnum.Unknown;
        }

        bool succeed = Enum.TryParse(carteVoteArea.ToString(), true, out
        Area parsedCarteVoteArea);
        Ensure.IsTrue(succeed, ErrorEnum.CommuneMergerMergeFrankingAreaParseFrankingAreaEnumFailed);

        foreach (var frankingArea in frankingAreas)
        {
            if (frankingArea.Area == null)
            {
                continue;
            }

            foreach (var area in frankingArea.Area)
            {
                if (area == parsedCarteVoteArea)
                {
                    return Convert(frankingArea.Priorite);
                }
            }
        }

        return PrioriteAllerEnum.Unknown;
    }

    private PrioriteAllerEnum Convert(Priorite prioriteAller)
    {
        bool succeed = Enum.TryParse(prioriteAller.ToString(), true, out
        PrioriteAllerEnum result);

        if (!succeed)
        {
            Logger.Warning(WarningEnum.CommuneMergerConvertPrioriteFailed,
                "Priorite Aller : [{0}]", prioriteAller.ToString());
        }

        return result;
    }

    internal PrioriteRetourEnum Convert(PrioriteRetour prioriteRetour)
    {
        bool succeed = Enum.TryParse(prioriteRetour.ToString(), true, out
        PrioriteRetourEnum result);

        if (!succeed)
        {
            Logger.Warning(WarningEnum.CommuneMergerConvertPrioriteFailed,
                "Priorite Retour : [{0}]", prioriteRetour.ToString());
        }

        return result;
    }
}
