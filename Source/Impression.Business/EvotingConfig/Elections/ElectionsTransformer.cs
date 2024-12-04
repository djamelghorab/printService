using Impression.Bo.EvotingConfig.Contest;
using Impression.Business.EvotingPrint;
using Impression.Contract;
using Impression.Enums;
using Impression.Generated.EvotingConfig.V60;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Impression.Business.EvotingConfig.Elections;

public class ElectionsTransformer
{
    private readonly string _writeInsName;

    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ElectionsTransformer));

    public ElectionsTransformer(string writeInsName)
    {
        _writeInsName = writeInsName;
    }

    public ElectionBo[] Transform(string contestIdentification, electionGroupBallotType[] electionGroupBallots)
    {
        if (electionGroupBallots == null)
        {
            return null;
        }

        var elections = new List<ElectionBo>();

        foreach (var electionGroupBallot in electionGroupBallots)
        {
            var result = ElectionGroupBallot(contestIdentification, electionGroupBallot);
            elections.AddRange(result);
        }

        return elections.ToArray();
    }

    private IEnumerable<ElectionBo> ElectionGroupBallot(string contestIdentification, electionGroupBallotType electionGroupBallot)
    {
        foreach (var election in electionGroupBallot?.electionInformation)
        {
            var result = Election(contestIdentification, electionGroupBallot, election);

            if (result != null)
            {
                yield return result;
            }
        }
    }

    private ElectionBo Election(string contestIdentification, electionGroupBallotType electionGroupBallot, electionInformationType electionInformation)
    {
        var election = new ElectionBo
        {
            CenteredType = GetCenteredType(electionInformation),
            TypeOfElection = GetTypeOfElection(electionInformation.election.typeOfElection),
            ElectionIdentification = electionInformation.election.electionIdentification,
            DomaineDInfluence = electionGroupBallot.domainOfInfluence,
            Cumul = GetCumul(electionInformation)
        };

        bool nombreSiegesParsed = int.TryParse(electionInformation.election.numberOfMandates, out int nombreSieges);
        if (!nombreSiegesParsed)
        {
            Logger.Warning(WarningEnum.ElectionGravityTransformerElectionNumberOfMandateInvalid,
                "Election Identification : [{0}]", electionInformation.election.electionIdentification);
        }
        election.NombreSieges = nombreSieges;

        election.ElectionDescription = ElectionDescription(electionInformation.election.electionDescription, DescriptionSize.Normal);
        election.ElectionDescriptionShort = ElectionDescription(electionInformation.election.electionDescription, DescriptionSize.Short);

        election.Listes = Listes(contestIdentification, electionInformation, election.CenteredType);

        return election;
    }

    private TypeOfElection GetTypeOfElection(electionTypeTypeOfElection typeOfElection)
    {
        var result = TypeOfElection.Unknown;

        switch (typeOfElection)
        {
            case electionTypeTypeOfElection.Item1:
                result = TypeOfElection.Proportional;
                break;
            case electionTypeTypeOfElection.Item2:
                result = TypeOfElection.Majority;
                break;
        }

        return result;
    }

    /// <summary>
    /// 20171016
    /// Pour savoir, si nous avons à faire avec une élection sans liste, vous pouvez :
    ///     - Vous baser sur la présence de valeurs sous candidate(referenceOnPosition et position)
    ///     - Voir qu’une seule liste est à disposition et que celle-ci est « listEmpty=True »
    ///     
    /// Seul la deuxième proposition est retenue dans la mesure où la XSD ne permet pas de valider la première proposition
    /// 
    /// </summary>
    /// <param name="electionInformation"></param>
    /// <returns></returns>
    private CenteredType GetCenteredType(electionInformationType electionInformation)
    {
        var result = CenteredType.Unknown;

        if (electionInformation.list == null
            || electionInformation.list.Length == 0)
        {
            Logger.Error(ErrorEnum.ElectionGravityTransformerGetCenteredTypeFailed,
                "Election Id : [{0}]", electionInformation.election.electionIdentification);
            return result;
        }

        int nbListe = electionInformation.list.Length;
        var premiereListe = electionInformation.list[0];

        result = nbListe == 1 && premiereListe.listEmpty ? CenteredType.CandidateCentered : CenteredType.PartyCentered;

        Logger.Info("Election type of Election Id : [{0}]",
            electionInformation.election.electionIdentification);

        return result;
    }

    private int GetCumul(electionInformationType electionInformation)
    {
        int cumul = 1;

        switch (electionInformation.election.candidateAccumulation)
        {
            case electionTypeCandidateAccumulation.Item1:
                cumul = 1;
                break;
            case electionTypeCandidateAccumulation.Item2:
                cumul = 2;
                break;
            case electionTypeCandidateAccumulation.Item3:
                cumul = 3;
                break;
        }

        return cumul;
    }

    private LabelLanguageValueBo[] ElectionDescription(
        electionDescriptionInformationTypeElectionDescriptionInfo[] electionDescriptions,
        DescriptionSize descriptionEnum)
    {
        var result = new List<LabelLanguageValueBo>();

        if (electionDescriptions == null)
        {
            return result.ToArray();
        }

        foreach (var electionDescription in electionDescriptions)
        {
            if (descriptionEnum == DescriptionSize.Short && !string.IsNullOrEmpty(electionDescription.electionDescriptionShort))
            {
                result.Add(new LabelLanguageValueBo
                {
                    Language = electionDescription.language.ToString(),
                    Value = electionDescription.electionDescriptionShort
                });
            }
            else if (descriptionEnum == DescriptionSize.Normal && !string.IsNullOrEmpty(electionDescription.electionDescription))
            {
                result.Add(new LabelLanguageValueBo
                {
                    Language = electionDescription.language.ToString(),
                    Value = electionDescription.electionDescription
                });
            }
        }

        return result.ToArray();
    }

    private ListBo[] Listes(string contestIdentification,
        electionInformationType electionInformation,
        CenteredType centeredType)
    {
        Ensure.IsTrue(centeredType != CenteredType.Unknown, ErrorEnum.ElectionGravityTransformerListesCenteredTypeUnknown);

        var listes = new List<ListBo>();

        if (centeredType == CenteredType.CandidateCentered)
        {
            var listeCandidatToAdd = ListeCandidateCentered(contestIdentification, electionInformation);
            if (listeCandidatToAdd != null)
            {
                listes.Add(listeCandidatToAdd);
            }
        }

        if (centeredType == CenteredType.PartyCentered && electionInformation.list != null)
        {
            foreach (var liste in electionInformation.list)
            {
                var listeToAdd = ListesPartyCentered(contestIdentification, electionInformation, liste);
                if (listeToAdd != null)
                {
                    listes.Add(listeToAdd);
                }
            }
        }

        WriteIns(contestIdentification, electionInformation, listes, centeredType);

        return listes.ToArray();
    }

    private void WriteIns(string contestIdentification,
        electionInformationType electionInformation,
        List<ListBo> listes,
        CenteredType centeredType)
    {
        if (!electionInformation.election.writeInsAllowed)
        {
            return;
        }

        if (centeredType == CenteredType.CandidateCentered)
        {
            AddWriteInsToList(contestIdentification, electionInformation, listes[0]);
            return;
        }

        if (!listes.Any(l => l.ListEmpty))
        {
            var listeVideCandidatsBlancs = new ListBo
            {
                ListEmpty = true,
                Candidats = Array.Empty<CandidateBo>(),
            };
            listes.Add(listeVideCandidatsBlancs);
            Logger.Error(ErrorEnum.ElectionGravityTransformerCreateWriteInsListeVideCandidatsBlancsNotExists,
                "ElectionId: [{0}]", electionInformation.election.electionIdentification);
        }

        var listBlank = listes.Where(l => l.ListEmpty).First();
        AddWriteInsToList(contestIdentification, electionInformation, listBlank);
    }

    private ListBo ListesPartyCentered(string contestIdentification, electionInformationType electionInformation, listType list)
    {
        var liste = new ListBo
        {
            OrdreSpecified = true
        };

        bool succeed = int.TryParse(list.listOrderOfPrecedence, out int ordre);

        if (succeed)
        {
            liste.Ordre = ordre;
        }
        else
        {
            liste.Ordre = 0;
            liste.OrdreSpecified = false;
            Logger.Warning(WarningEnum.ElectionGravityTransformerListeListOrderOfPrecedenceConversionFailed,
                "List Identification : [{0}] Cannot convert to int <listOderOfPrecedence>",
                list.listIdentification);
        }

        liste.NoOfficiel = list.listIndentureNumber;

        liste.CodeIdentifierKey = OptionIdentifier(
            contestIdentification,
            electionInformation.election.electionIdentification,
            list.listIdentification);

        liste.ListDescription = ListDescription(list.listDescription, DescriptionSize.Normal);
        liste.ListDescriptionShort = ListDescription(list.listDescription, DescriptionSize.Short);

        var candidatsInformationType = list.candidatePosition;
        var candidatsType = electionInformation.candidate;

        liste.Candidats = CandidatsPartyCentered(
            contestIdentification,
            electionInformation.election.electionIdentification,
            list.listIdentification,
            candidatsType,
            candidatsInformationType);

        //20171004
        // Auparavant, dans ECH0157, on devait trouver par nous même si on était face à une liste de candidat blanc.
        // Désormais, cette donnée est disponible directement.
        liste.ListEmpty = list.listEmpty;

        return liste;
    }

    private void AddWriteInsToList(string contestIdentification, electionInformationType electionInformation, ListBo liste)
    {
        var listVideCandidatsBlancsWriteIns = new List<CandidateBo>();
        listVideCandidatsBlancsWriteIns.AddRange(liste.Candidats);

        var i = 1;

        foreach (var writeInCandidate in electionInformation.writeInCandidate)
        {
            string key = CodeIndexKey.CreateWriteIns(
                contestIdentification,
                electionInformation.election.electionIdentification,
                writeInCandidate.writeInCandidateIdentification);

            string nom = string.Format(_writeInsName, i);

            var writeIns = new CandidateBo
            {
                Nom = nom,
                Prenom = string.Empty,
                NoOfficiel = string.Empty,
                CodeIdentifierKey = key,
                CandidatType = CandidateType.WriteIns,
            };

            listVideCandidatsBlancsWriteIns.Add(writeIns);

            i++;
        }

        liste.Candidats = listVideCandidatsBlancsWriteIns.ToArray();
    }

    private ListBo ListeCandidateCentered(string contestIdentification, electionInformationType electionInformation)
    {
        var liste = new ListBo();

        var listeCandidatBlanc = electionInformation.list.FirstOrDefault();

        if (listeCandidatBlanc == null)
        {
            return liste;
        }

        var candidats = CandidatsCandidateCentered(contestIdentification, electionInformation, listeCandidatBlanc);

        liste.OrdreSpecified = true;
        bool succeed = int.TryParse(listeCandidatBlanc.listOrderOfPrecedence, out int ordre);

        if (succeed)
        {
            liste.Ordre = ordre;
        }
        else
        {
            liste.Ordre = 0;
            liste.OrdreSpecified = false;
            Logger.Warning(WarningEnum.ElectionGravityTransformerListeListOrderOfPrecedenceConversionFailed,
                "List Identification : [{0}] Cannot convert to int <listOderOfPrecedence>",
                listeCandidatBlanc.listIdentification);
        }

        liste.NoOfficiel = listeCandidatBlanc.listIndentureNumber;

        liste.CodeIdentifierKey = string.Empty;

        liste.ListDescription = ListDescription(listeCandidatBlanc.listDescription, DescriptionSize.Normal);
        liste.ListDescriptionShort = ListDescription(listeCandidatBlanc.listDescription, DescriptionSize.Short);

        liste.Candidats = candidats;

        return liste;
    }

    private CandidateBo[] CandidatsCandidateCentered(string contestIdentification, electionInformationType electionInformation, listType listeCandidatBlanc)
    {
        var candidats = new List<CandidateBo>();

        //Candidats libre

        if (electionInformation.candidate != null)
        {
            foreach (var candidat in electionInformation.candidate)
            {
                var candidatToAdd = CandidatCandidateCentered(
                    contestIdentification,
                    electionInformation.election.electionIdentification,
                    candidat);

                candidats.Add(candidatToAdd);
            }
        }

        //Candidats blanc

        if (listeCandidatBlanc != null && listeCandidatBlanc.listEmpty)
        {
            foreach (var cadidateBlanc in listeCandidatBlanc.candidatePosition)
            {
                var candidatToAdd = CandidatBlancCandidateCentered(
                    contestIdentification,
                    electionInformation.election.electionIdentification,
                    listeCandidatBlanc,
                    cadidateBlanc);

                candidats.Add(candidatToAdd);
            }
        }

        return candidats.ToArray();
    }

    private LabelLanguageValueBo[] ListDescription(
        listDescriptionInformationTypeListDescriptionInfo[] descriptionsInfos,
        DescriptionSize descriptionEnum)
    {
        var result = new List<LabelLanguageValueBo>();

        if (descriptionsInfos == null)
        {
            return result.ToArray();
        }

        foreach (var descriptionInfo in descriptionsInfos)
        {
            if (descriptionEnum == DescriptionSize.Short && !string.IsNullOrEmpty(descriptionInfo.listDescriptionShort))
            {
                result.Add(new LabelLanguageValueBo
                {
                    Language = descriptionInfo.language.ToString(),
                    Value = descriptionInfo.listDescriptionShort
                });
            }
            else if (descriptionEnum == DescriptionSize.Normal && !string.IsNullOrEmpty(descriptionInfo.listDescription))
            {
                result.Add(new LabelLanguageValueBo
                {
                    Language = descriptionInfo.language.ToString(),
                    Value = descriptionInfo.listDescription
                });
            }
        }

        return result.ToArray();
    }

    private string OptionIdentifier(string contestIdentification, string electionIdentification, string listIdentification)
    {
        if (string.IsNullOrEmpty(electionIdentification))
        {
            Logger.Error(ErrorEnum.ElectionGravityTransformerListeElectionIdentificationNull,
                "contestIdentification: {0}", contestIdentification);
        }
        if (string.IsNullOrEmpty(listIdentification))
        {
            Logger.Error(ErrorEnum.ElectionGravityTransformerListeListIdentificationNull,
                "contestIdentification: {0}", contestIdentification);
        }

        string key = CodeIndexKey.CreateList(
            contestIdentification,
            electionIdentification,
            listIdentification);

        return key;
    }

    private CandidateBo[] CandidatsPartyCentered(
                                string contestIdentification,
                                string electionidentification,
                                string listIdentification,
                                candidateType[] candidatsType,
                                candidatePositionType[] candidatsInformationType)
    {
        var candidats = new List<CandidateBo>();

        if (candidatsInformationType != null)
        {
            foreach (var candidatType in candidatsInformationType)
            {
                var candidatToAdd = CandidatPartyCentered(
                    contestIdentification,
                    electionidentification,
                    listIdentification,
                    candidatsType,
                    candidatType);

                if (candidatToAdd != null)
                {
                    candidats.Add(candidatToAdd);
                }
            }
        }

        return candidats.ToArray();
    }

    private CandidateBo CandidatPartyCentered(string contestIdentification,
                              string electionidentification,
                              string listIdentification,
                              candidateType[] candidatsType,
                              candidatePositionType candidatInformationType)
    {
        var candidat = new CandidateBo
        {
            NoOfficiel = candidatInformationType.candidateReferenceOnPosition
        };

        string key = CodeIndexKey.CreatePartialCandidateList(contestIdentification,
            electionidentification,
            listIdentification,
            candidatInformationType.candidateListIdentification);

        candidat.CodeIdentifierKey = key;

        bool candidateFind = false;

        if (candidatsType != null)
        {
            foreach (var c in candidatsType)
            {
                if (candidatInformationType.candidateIdentification == c.candidateIdentification)
                {
                    candidateFind = true;
                    candidat.Nom = c.familyName;
                    candidat.Prenom = c.callName ?? c.firstName;
                    candidat.CandidatType = CandidateType.Candidat;
                    break;
                }
            }
        }

        if (!candidateFind)
        {
            //Nous avons affaire à un candidat blanc dans ce cas.

            candidat.Nom = string.Empty;
            candidat.Prenom = string.Empty;
            candidat.CandidateText = CandidatText(candidatInformationType.candidateTextOnPosition);
            candidat.CandidatType = CandidateType.CandidatBlanc;
        }

        return candidat;
    }

    private CandidateBo CandidatCandidateCentered(string contestIdentification,
        string electionIdentification,
        candidateType candidat)
    {
        var boCandidat = new CandidateBo
        {
            NoOfficiel = candidat.referenceOnPosition,
            Prenom = candidat.callName ?? candidat.firstName,
            Nom = candidat.familyName,
            CandidatType = CandidateType.Candidat
        };

        string key = CodeIndexKey.CreatePartialCandidateCentered(contestIdentification,
            electionIdentification,
            candidat.candidateIdentification);

        boCandidat.CodeIdentifierKey = key;

        return boCandidat;
    }

    private CandidateBo CandidatBlancCandidateCentered(string contestIdentification,
          string electionidentification,
          listType listType,
          candidatePositionType candidatInformationType)
    {
        var candidat = new CandidateBo
        {
            NoOfficiel = candidatInformationType.candidateReferenceOnPosition,
            Nom = string.Empty,
            Prenom = string.Empty,
            CandidateText = CandidatText(candidatInformationType.candidateTextOnPosition),
            CandidatType = CandidateType.CandidatBlanc
        };

        string key = CodeIndexKey.CreatePartialCandidateBlancCentered(contestIdentification,
            electionidentification,
            listType.listIdentification,
            candidatInformationType.candidateListIdentification);

        candidat.CodeIdentifierKey = key;

        return candidat;
    }

    private LabelLanguageValueBo[] CandidatText(candidateTextInformationTypeCandidateTextInfo[] candidateTextInfos)
    {
        var result = new List<LabelLanguageValueBo>();

        if (candidateTextInfos == null)
        {
            return result.ToArray();
        }

        foreach (var candidateTextInfo in candidateTextInfos)
        {
            if (!string.IsNullOrEmpty(candidateTextInfo.candidateText))
            {
                result.Add(new LabelLanguageValueBo
                {
                    Language = candidateTextInfo.language.ToString(),
                    Value = candidateTextInfo.candidateText
                });
            }
        }

        return result.ToArray();
    }
}
