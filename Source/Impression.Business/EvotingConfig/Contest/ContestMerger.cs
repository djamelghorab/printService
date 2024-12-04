using Impression.Bo.CarteVote;
using Impression.Bo.EvotingConfig.Contest;
using Impression.Bo.EvotingConfig.Register;
using Impression.Business.EvotingConfig.NameLengthChecker;
using Impression.Business.EvotingConfig.OpeningHours;
using Impression.Business.EvotingPrint;
using Impression.Contract;
using Impression.Enums;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Impression.Business.EvotingConfig.Contest;

public class ContestMerger
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ContestMerger));

    private readonly IDateTimeFormatter _datesHeuresOuvertureUrneElectroniqueFormater;
    private readonly ICandidateNameLengthChecker _candidatesSubstring;

    public ContestMerger(IDateTimeFormatter datesHeuresOuvertureUrneElectroniqueFormater,
        ICandidateNameLengthChecker candidatesSubstring)
    {
        _datesHeuresOuvertureUrneElectroniqueFormater = datesHeuresOuvertureUrneElectroniqueFormater;
        _candidatesSubstring = candidatesSubstring;
    }

    public void Merge(CarteVote c, ContestBo s)
    {
        var votationFribourg = Votation(s, c.DomaineDInfluence);

        var elections = new List<ElectionBo>();

        if (c.DomaineDInfluence != null)
        {
            elections = Elections(s, c.DomaineDInfluence);
        }

        c.DateScrutin_DD_MM_YYYY = Date_DD_MMMM_YYYY(s.Date);
        c.DateScrutin_DD_MMMM_YYYY_DE = Date_DD_MMMM_YYYY_DE(s.Date);

        HeureOuvertureFermetureUrne(c, s);

        c.GroupeVotation = GroupeVotation(votationFribourg, c.DomaineDInfluence);

        c.Elections = Elections(elections, c.DomaineDInfluence);

        c.ScrutinDuTitreFrDe = ScrutinDuTitreFrDe(c.GroupeVotation, c.Elections);
    }

    internal void HeureOuvertureFermetureUrne(CarteVote c, ContestBo s)
    {
        c.DatesHeuresOuvertureUrneElectroniqueFr = string.Empty;
        c.DatesHeuresOuvertureUrneElectroniqueDe = string.Empty;

        if (c.ElecteurAuthorization == null || s.Authorizations == null)
        {
            return;
        }

        string electeurAuthorization = c.ElecteurAuthorization;

        foreach (var scrutinAuthorization in s.Authorizations)
        {
            if (scrutinAuthorization.authorizationIdentification.Equals(electeurAuthorization, StringComparison.Ordinal))
            {
                c.DatesHeuresOuvertureUrneElectroniqueFr = _datesHeuresOuvertureUrneElectroniqueFormater.FormatFr(
                    scrutinAuthorization.authorizationFromDate,
                    scrutinAuthorization.authorizationToDate);
                c.DatesHeuresOuvertureUrneElectroniqueDe = _datesHeuresOuvertureUrneElectroniqueFormater.FormatDe(
                    scrutinAuthorization.authorizationFromDate,
                    scrutinAuthorization.authorizationToDate);
            }
        }
    }

    /// <summary>
    /// Parse une string en DateTime et retourne la date au format "dd.MM.yyyy".
    /// sDate 01/01/2018 12:00 -> 01.01.2018
    /// </summary>
    /// <param name="sDate"></param>
    /// <returns></returns>
    internal string Date_DD_MMMM_YYYY(string sDate)
    {
        if (string.IsNullOrEmpty(sDate))
        {
            return string.Empty;
        }

        var dateTime = DateTime.Parse(sDate);

        string result = dateTime.ToString("dd.MM.yyyy");
        return result;
    }

    /// <summary>
    /// Parse une string en DateTime et retourne la date au format "d. MMMM yyyy" avec une culture "de-DE".
    /// sDate 01/01/2018 12:00 -> 1. Januar 2018
    /// </summary>
    /// <param name="sDate"></param>
    /// <returns></returns>
    internal string Date_DD_MMMM_YYYY_DE(string sDate)
    {
        if (string.IsNullOrEmpty(sDate))
        {
            return string.Empty;
        }

        var dateTime = DateTime.Parse(sDate);

        var culture = CultureInfo.CreateSpecificCulture("de-DE");
        string result = dateTime.ToString("d. MMMM yyyy", culture);
        return result;
    }

    private string ScrutinDuTitreFrDe(List<GroupeVotation> votationsFribourg, List<Election> electionsFribourg)
    {
        string scrutinDu = "Scrutin du / Urnengang vom";
        string votationDu = "Votation du / Abstimmung vom";
        string electionDu = "Election du / Wahl vom";

        bool hasVotations = votationsFribourg != null && votationsFribourg.Any();
        bool hasElections = electionsFribourg != null && electionsFribourg.Any();

        if (hasVotations && !hasElections)
        {
            return votationDu;
        }
        else if (hasElections && !hasVotations)
        {
            return electionDu;
        }
        else
        {
            return scrutinDu;
        }
    }

    private IEnumerable<VoteBo> Votation(ContestBo s, DomainOfInfluenceBo[] domainesdinfluence)
    {
        if (s.Votations == null)
        {
            return new List<VoteBo>();
        }
        if (domainesdinfluence == null)
        {
            return new List<VoteBo>();
        }

        var result = new List<VoteBo>();
        foreach (var objet in s.Votations)
        {
            foreach (var domaine in domainesdinfluence)
            {
                if (objet.DomaineDInfluence == domaine.Id)
                {
                    result.Add(objet);
                }
            }
        }
        return result;
    }

    private List<ElectionBo> Elections(ContestBo s, DomainOfInfluenceBo[] droitselecteur)
    {
        if (s.Elections == null)
        {
            return null;
        }

        var elections = new List<ElectionBo>();

        foreach (var election in s.Elections)
        {
            var electionTmp = ElectionInDomainDInfluence(election, droitselecteur);
            if (electionTmp != null)
            {
                elections.Add(electionTmp);
            }
        }

        return elections;
    }

    private ElectionBo ElectionInDomainDInfluence(ElectionBo election, DomainOfInfluenceBo[] droitselecteur)
    {
        return election == null ? null : InDomainDInfluence(droitselecteur, election.DomaineDInfluence) ? election : null;
    }

    private bool InDomainDInfluence(DomainOfInfluenceBo[] domainesDinfluenceCarteVote, string domaineDinfluenceElection)
    {
        foreach (var domaineDinfluenceCarteVote in domainesDinfluenceCarteVote)
        {
            if (domaineDinfluenceElection == domaineDinfluenceCarteVote.Id)
            {
                return true;
            }
        }
        return false;
    }

    private List<Election> Elections(List<ElectionBo> electionsXml,
        DomainOfInfluenceBo[] domainesDinfluence)
    {
        if (electionsXml == null
            || electionsXml.Count == 0)
        {
            return null;
        }

        var elections = new List<Election>();

        foreach (var electionXml in electionsXml)
        {
            var electionToAdd = Election(electionXml, domainesDinfluence);

            if (electionToAdd != null)
            {
                elections.Add(electionToAdd);
            }
        }

        return elections;
    }

    private Election Election(ElectionBo electionXml,
        DomainOfInfluenceBo[] domainesDinfluence)
    {
        if (electionXml == null)
        {
            return null;
        }

        var typeOfElection = TypeOfElection(electionXml);
        var centeredType = CenteredType(electionXml);
        ListBo listeVideCandidatsBlancs = null;

        if (centeredType != CenteredTypeEnum.CandidateCentered)
        {
            listeVideCandidatsBlancs = ListeVideCandidatsBlancs(electionXml);
        }

        var result = new Election
        {
            TypeOfElection = typeOfElection,
            CenteredType = centeredType,
            Cumul = electionXml.Cumul,
            ElectionIdentification = electionXml.ElectionIdentification,
            ElectionDescription = LabelLanguageValue(electionXml.ElectionDescription),
            ElectionDescriptionShort = LabelLanguageValue(electionXml.ElectionDescriptionShort),
            DomaineDInfluence = DomaineDInfluence(electionXml.DomaineDInfluence, domainesDinfluence),

            Listes = (from liste in electionXml.Listes
                      select List(liste, electionXml, listeVideCandidatsBlancs)).ToList()
        };

        return result;
    }

    private TypeOfElectionEnum TypeOfElection(ElectionBo electionXml)
    {
        bool succeed = Enum.TryParse<TypeOfElectionEnum>(electionXml.TypeOfElection.ToString(), false, out var result);
        if (!succeed || result == TypeOfElectionEnum.Unknown)
        {
            Logger.Error(ErrorEnum.ScrutinMergerTypeOfElectionFailed,
                "Election id : [{0}]", electionXml.ElectionIdentification);
        }

        return result;
    }

    private CenteredTypeEnum CenteredType(ElectionBo electionXml)
    {
        bool succeed = Enum.TryParse<CenteredTypeEnum>(electionXml.CenteredType.ToString(), false, out var result);
        if (!succeed || result == CenteredTypeEnum.Unknown)
        {
            Logger.Error(ErrorEnum.ScrutinMergerCenteredTypeFailed,
                "Election id : [{0}]", electionXml.ElectionIdentification);
        }

        return result;
    }

    private ListBo ListeVideCandidatsBlancs(ElectionBo electionEch0157)
    {
        var listes = electionEch0157.Listes;

        foreach (var liste in listes)
        {
            if (liste.ListEmpty)
            {
                return liste;
            }
        }

        Logger.Error(ErrorEnum.ScrutinMergerListeVideCandidatsBlancsListeVideCandidatsBlancsNotFound, "Election id: [{0}]", electionEch0157.ElectionIdentification);

        return null;
    }

    private Liste List(ListBo liste,
        ElectionBo election,
        ListBo listeVideCandidatsBlancs)
    {
        var candidatsBlancs = Array.Empty<CandidateBo>();
        if (listeVideCandidatsBlancs != null)
        {
            candidatsBlancs = listeVideCandidatsBlancs.Candidats;
        }

        var result = new Liste
        {
            Ordre = liste.Ordre,
            Code1OptionId = liste.CodeIdentifierKey,
            // Code2OptionId = listeVideCandidatsBlancs != null ? listeVideCandidatsBlancs.OptionIdentifier : string.Empty,
            No = liste.NoOfficiel,
            NomPrenom = string.Empty, //ListDescription est utilisé pour Gravity
            ListDescription = LabelLanguageValue(liste.ListDescription),
            ListDescriptionShort = LabelLanguageValue(liste.ListDescriptionShort),
            Candidats = Candidates(liste.Candidats, election, candidatsBlancs),
            ListEmpty = liste.ListEmpty
        };

        return result;
    }

    //20181017
    //Nous avions une propriété Tri de type int dans la classe Candidat.
    //Cette propriété était utilisé uniquement à cet endroit pour que les données 
    //de sorties soient dans le même ordre que les données d'entrées.
    //En effet, le multithreading pouvait modifier cet ordre.
    private List<Candidat> OrderAndConvert(List<Tuple<int, Candidat>> tuples)
    {
        var result = new List<Candidat>();

        tuples = tuples.OrderBy(x => x.Item1).ToList();

        tuples.ForEach(x =>
        {
            result.Add(x.Item2);
        });

        return result;
    }

    private List<Candidat> Candidates(CandidateBo[] candidats,
        ElectionBo election,
        CandidateBo[] candidatsBlancs)
    {
        Logger.Debug("Merge [Candidats.Length and Cumul of Election id : {0}]", election.ElectionIdentification);

        if (election.Cumul != 1
            && election.Cumul != 2
            && election.Cumul != 3)
        {
            Logger.Error(ErrorEnum.ScrutinMergerCandidatsGravityInvalidCumul, "Merge [Election.Cumul of Election id : {0}]", election.ElectionIdentification);
        }

        var candidatsToReturn = new ConcurrentDictionary<string, Tuple<int, Candidat>>();

        // 2017.11.08
        // Si la liste des candidats blancs est trop petite, le programme génère une erreur volontairement et s'arrête. 
        if (candidatsBlancs.Length < candidats.Length
            && election.CenteredType != Bo.EvotingConfig.Contest.CenteredType.CandidateCentered)
        {
            Logger.Error(ErrorEnum.ScrutinMergerListeCandidatsBlancsNotComplete,
                "candidatsBlancs.Length and candidats.Length of election id : [{0}]",
                election.ElectionIdentification);

            return OrderAndConvert(candidatsToReturn.Values.ToList());
        }

        int tri = 0;

        foreach (var candidat in candidats)
        {
            string key = candidat.CandidatType != CandidateType.Candidat
                ? Guid.NewGuid().ToString()
                : candidat.NoOfficiel;

            string numero = candidat.NoOfficiel;

            string code1Key;
            string code2Key = string.Empty;
            string code3Key = string.Empty;

            if (candidat.CandidatType != CandidateType.WriteIns)
            {
                code1Key = CodeIndexKey.CreateCandidate(candidat.CodeIdentifierKey, 1);
                code2Key = CodeIndexKey.CreateCandidate(candidat.CodeIdentifierKey, 2);
                code3Key = CodeIndexKey.CreateCandidate(candidat.CodeIdentifierKey, 3);
            }
            else
            {
                code1Key = candidat.CodeIdentifierKey;
            }

            string nomPrenom = NomPrenom(candidat);
            var candidatType = CandidatType(candidat);

            candidatsToReturn.AddOrUpdate(key,
                (_) => new Tuple<int, Candidat>(
                    tri,
                    new Candidat
                    {
                        CandidatType = candidatType,
                        No = numero,
                        NomPrenom = nomPrenom,
                        CandidateText = LabelLanguageValue(candidat.CandidateText),
                        Code1OptionId = code1Key,
                        Code2OptionId = code2Key,
                        Code3OptionId = code3Key,
                        Sort = (int)candidatType,
                    }
                ),
                (_, t) =>
                {
                    // Dans le cas de 1 candidats présent plusieurs fois dans une liste, il est possible 
                    // que nous arrivions dans ce cas borderline. Ne rien faire avec ce candidat si il est
                    // complètement identique
                    var c = t.Item2;

                    if (c.CandidatType.ToString() == candidat.CandidatType.ToString()
                        && c.No == numero
                        && c.NomPrenom == nomPrenom
                        && c.Code1OptionId == code1Key
                        && c.Code2OptionId == code2Key
                        && c.Code3OptionId == code3Key)
                    {
                        return t;
                    }

                    Logger.Error(ErrorEnum.ScrutinMergerCandidatsGravityInvalidCandidatDefinition,
                        "Merge [Candidat.OptionIdentifier of candidat id : {0}]", candidat.CodeIdentifierKey);

                    return t;
                }
            );

            tri++;
        }

        return OrderAndConvert(candidatsToReturn.Values.ToList());
    }

    internal string NomPrenom(CandidateBo candidat)
    {
        string result = string.Empty;

        //20181123
        //Les candidats sont gérés au niveau de la XSL, ici on return string.empty.
        //Ils prennent la valeur multilingue du CandidatText.
        if (candidat.CandidatType == CandidateType.CandidatBlanc)
        {
            return result;
        }

        if (candidat.CandidatType == CandidateType.WriteIns)
        {
            result = candidat.Nom;
            return result;
        }

        result = string.Format("{0} {1}", candidat.Nom, candidat.Prenom);
        _candidatesSubstring.IsCandidateNameLong(candidat.CodeIdentifierKey, result);

        return result;
    }

    internal CandidatTypeEnum CandidatType(CandidateBo candidat)
    {
        if (candidat.CandidatType == CandidateType.Unknown)
        {
            Logger.Warning(WarningEnum.ScrutinMergerCandidatTypeUnknown,
                "Candidat Id : [{0}]", candidat.CodeIdentifierKey);
        }

        string value = candidat.CandidatType.ToString();

        bool succeed = Enum.TryParse<CandidatTypeEnum>(value, false, out var result);

        Ensure.IsTrue(succeed, ErrorEnum.ScrutinMergerCandidatTypeTryParseFailed);

        return result;
    }

    private List<Votation> Votation(IEnumerable<VoteBo> votations)
    {
        var result = from v in votations
                     select new Votation
                     {
                         No = v.CodeObjet,
                         NoObjet = v.NoObjet,
                         Grouped = false,
                         Objet = v.Libelle,
                         BallotQuestion = LabelLanguageValue(v.BallotQuestion),
                         BallotQuestionTitle = LabelLanguageValue(v.BallotQuestionTitle),
                         OuiOptionId = OptionId(AnswerType.Oui, v.Reponses),
                         NonOptionId = OptionId(AnswerType.Non, v.Reponses),
                         BlancOptionId = OptionId(AnswerType.Blanc, v.Reponses),
                         InitiativeOptionId = OptionId(AnswerType.Initiative, v.Reponses),
                         ContreProjetOptionId = OptionId(AnswerType.Contreprojet, v.Reponses),
                         Answers = v.Reponses.Select(r => new Answer
                         {
                             AnswerInfo = LabelLanguageValue(r.AnswerInfo),
                             CodeOptionId = r.CodeIdentifierKey
                         }).ToList(),
                         IsTieBreakQuestion = v.IsTieBreakQuestion,
                     };

        var listresult = result.ToList();

        ApplyGroup(listresult);

        return listresult;
    }

    private List<GroupeVotation> GroupeVotation(IEnumerable<VoteBo> votations,
        DomainOfInfluenceBo[] domainesDInfluence)
    {
        var dictionary =
            new Dictionary<string, List<VoteBo>>();

        var keys = votations.Select(v => v.DomaineDInfluence).Distinct();

        foreach (string key in keys)
        {
            dictionary.Add(key, new List<VoteBo>());
        }

        foreach (var v in votations)
        {
            dictionary[v.DomaineDInfluence].Add(v);
        }

        var listresult = new List<GroupeVotation>();

        foreach (string key in keys)
        {
            var domaineDInfluence = DomaineDInfluence(key, domainesDInfluence);
            var voteDescription = LabelLanguageValue(dictionary[key].First().VoteDescription);

            listresult.Add(
                new GroupeVotation
                {
                    DomaineDInfluence = domaineDInfluence,
                    VoteIdentification = dictionary[key].First().VoteIdentification,
                    VoteDescription = voteDescription,
                    Votation = Votation(dictionary[key])
                }
            );
        }

        foreach (var result in listresult)
        {
            ApplyGroup(result.Votation);
        }

        return listresult;
    }

    private DomainOfInfluenceBo DomaineDInfluence(string domaineDInfluenceId,
        DomainOfInfluenceBo[] domainesDInfluence)
    {
        foreach (var domaineDInfluence in domainesDInfluence)
        {
            if (domaineDInfluence.Id == domaineDInfluenceId)
            {
                return domaineDInfluence;
            }
        }

        Logger.Error(ErrorEnum.ScrutinMergerDomaineDInfluenceNotFound, "Domain influence ID : {0}", domaineDInfluenceId);

        return new DomainOfInfluenceBo();
    }

    /// <summary>
    /// 20160531
    /// Il convient de supprimer ou alléger les lignes qui séparent les 
    /// objets d'une même votation complexe 1a, 1b, 1c
    /// Pour ce faire, nous avons besoin de savoir que les objets appartiennent
    /// au même groupe et les objets du même groupe doivent se suivre.
    /// 
    /// Ainsi :
    /// 
    /// votation 1a
    /// votation 1b
    /// votation 1c
    /// votation 2
    /// votation 3
    /// 
    /// Sortira :
    /// 
    /// votation 1a  |  Grouped 
    /// votation 1b  |  Grouped 
    /// votation 1c  |
    /// votation 2   |
    /// votation 3   |
    /// 
    /// </summary>
    /// <param name="votations"></param>
    private void ApplyGroup(List<Votation> votations)
    {
        Votation previous = null;
        foreach (var votation in votations)
        {
            if (previous == null)
            {
                previous = votation;
                continue;
            }

            if (votation == null)
            {
                continue;
            }

            if (votation.NoObjet == previous.NoObjet)
            {
                previous.Grouped = true;
            }

            previous = votation;
        }
    }

    private string OptionId(AnswerType reponse, AnswerBo[] option)
    {
        foreach (var o in option)
        {
            if (o.Reponse == reponse)
            {
                return o.CodeIdentifierKey;
            }
        }
        return string.Empty;
    }

    internal LanguageLabels LabelLanguageValue(LabelLanguageValueBo[] labelLanguageValues)
    {
        var result = new LanguageLabels();

        if (labelLanguageValues == null)
        {
            result.Dico = new Dictionary<string, string>();
            return result;
        }

        result.Dico = labelLanguageValues.ToDictionary(label => label.Language.ToLower(),
                                                       label => label.Value);
        return result;
    }
}
