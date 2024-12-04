using Impression.Bo.CarteVote;
using Impression.Business.Configuration.Interfaces;
using Impression.Enums;
using System;
using System.Collections.Generic;
using System.Xml;

namespace Impression.Business.VotingCard;

public class CarteVoteXmlWriter
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(CarteVoteXmlWriter));

    private readonly int _pageNumberStartAt;
    private readonly int _pagesBannerStart;
    private readonly int _pagesBannerEnd;
    private readonly bool _isDebug;

    public CarteVoteXmlWriter(ICarteVoteXmlWriterConfig config, bool isDebug)
    {
        _pageNumberStartAt = config.XslFoPageNumberStartAt;
        _pagesBannerStart = config.XslFoPagesBannerStart;
        _pagesBannerEnd = config.XslFoPagesBannerEnd;
        _isDebug = isDebug;
    }

    public void Begin(XmlWriter xml)
    {
        xml.WriteStartDocument();
        xml.WriteStartElement("scrutin");
        WriteField(xml, "debug", _isDebug ? "true" : "false");
    }

    public void CoverPage(XmlWriter xml, CoverPage c)
    {
        if (c == null)
        {
            return;
        }
        xml.WriteStartElement("coverpage");
        WriteField(xml, "bannerdebut1", c.BannerDebut1);
        WriteField(xml, "bannerdebut2", c.BannerDebut2);
        WriteField(xml, "bannerfin", c.BannerFin);
        WriteField(xml, "nomdufichier", c.NomDuFichier);
        WriteField(xml, "nombredenveloppe", c.NombreDEnveloppe);
        WriteField(xml, "application", c.Application);
        WriteField(xml, "datedeproduction", c.DateDeProduction);
        WriteField(xml, "heuredeproduction", c.HeureDeProduction);
        WriteField(xml, "media", c.Media);
        WriteField(xml, "nombredecopie", c.NombreDeCopie);
        WriteField(xml, "nombredecoteparpage", c.NombreDeCoteParPage);
        WriteField(xml, "typedimpression", c.TypeDImpression);
        WriteField(xml, "affranchissement", c.Affranchissement);
        WriteField(xml, "misesouspli", c.MiseSousPli);
        WriteField(xml, "commentaire", c.Commentaire);
        WriteField(xml, "applicationkern", c.ApplicationKern);
        WriteField(xml, "typedenveloppe", c.TypeDEnveloppe);
        WriteField(xml, "traitement", c.Traitement);
        WriteField(xml, "jourdelivraison", c.JourDeLivraison);
        WriteField(xml, "papiercartecolor", c.PapierCarteColor);

        // 1 page d'entete recto-verso = 2 pages
        int startat = _pageNumberStartAt - _pagesBannerStart;
        string evenOrOdd = startat % 2 == 0 ? "auto-even" : "auto-odd";
        WriteField(xml, "pagenumberstartat", startat.ToString());
        WriteField(xml, "pagenumberstartevenorodd", evenOrOdd);
        WriteField(xml, "pagenumberbannerstart", _pagesBannerStart.ToString());
        WriteField(xml, "pagenumberbannerend", _pagesBannerEnd.ToString());

        xml.WriteEndElement();
    }

    public void End(XmlWriter xml)
    {
        xml.WriteEndElement();
        xml.WriteEndDocument();
    }

    public void Carte(XmlWriter xml, CarteVote c)
    {
        xml.WriteStartElement("electeur");
        WriteField(xml, "typeelecteur", c.TypeElecteur.ToString());

        WriteField(xml, "position", c.Position.ToString());
        WriteField(xml, "firstpageindexrecordabraxas", c.FirstPageIndexRecordAbraxas);
        WriteField(xml, "remainingpagesindexrecordabraxas", c.RemainingPagesIndexRecordAbraxas);
        WriteField(xml, "firstpageindexrecordbaumer", c.FirstPageIndexRecordBaumer);
        WriteField(xml, "remainingpagesindexrecordbaumer", c.RemainingPagesIndexRecordBaumer);
        WriteField(xml, "genre", c.Genre);
        WriteField(xml, "nomprenom", c.NomPrenom);
        WriteField(xml, "adresse1", c.Adresse1);
        WriteField(xml, "adresse2", c.Adresse2);
        WriteField(xml, "adresse3", c.Adresse3);
        WriteField(xml, "adresse4", c.Adresse4);
        WriteField(xml, "adresse5", c.Adresse5);
        WriteField(xml, "adresse6", c.Adresse6);
        WriteField(xml, "adresse7", c.Adresse7);
        WriteField(xml, "ppnpa", c.PpNpa);
        WriteField(xml, "communede", c.CommuneDe);
        WriteField(xml, "reference", c.Reference);
        //On affiche le code qui est espacé
        WriteField(xml, "refelecteurprintstandard", c.RefElecteurPrintStandard);
        WriteField(xml, "voteridentification", c.VoterIdentification);
        WriteField(xml, "droits", c.Droits);
        WriteField(xml, "datescrutin", c.DateScrutin);
        WriteField(xml, "datescrutinddmmyyyy", c.DateScrutin_DD_MM_YYYY);
        WriteField(xml, "datescrutinddmmmmyyyyde", c.DateScrutin_DD_MMMM_YYYY_DE);
        WriteField(xml, "datesheuresouvertureurneelectroniquefr", c.DatesHeuresOuvertureUrneElectroniqueFr);
        WriteField(xml, "datesheuresouvertureurneelectroniquede", c.DatesHeuresOuvertureUrneElectroniqueDe);
        WriteField(xml, "scrutindutitre", c.ScrutinDuTitreFrDe);
        WriteField(xml, "scrutindu", c.ScrutinDu);
        WriteField(xml, "fileimagedir", c.FileImageDir);
        WriteField(xml, "imagecommune", c.ImageCommune);
        WriteField(xml, "imagecanton", c.ImageCanton);
        WriteField(xml, "imageallerpriority", c.ImageAllerPriority);
        WriteField(xml, "imageretourpriority", c.ImageRetourPriority);
        WriteField(xml, "imagedatamatrixaller", c.ImageDatamatrixAller);
        WriteField(xml, "imagedatamatrixretour", c.ImageDatamatrixRetour);
        WriteField(xml, "imagearrow", c.ImageArrow);
        WriteField(xml, "imagearrowup", c.ImageArrowUp);

        WriteField(xml, "imagecodedinitialisation", c.ImageCodeDInitialisation);
        WriteField(xml, "imagecodedeconfirmation", c.ImageCodeDeConfirmation);
        WriteField(xml, "imagecodedefinalisation", c.ImageCodeDeFinalisation);
        WriteField(xml, "imagecodedeverification", c.ImageCodeDeVerification);

        WriteField(xml, "codebarre", c.CodeBarre);
        WriteField(xml, "adresseguichet", c.Guichet);
        WriteField(xml, "codevalidation", c.CodeValidation);
        WriteField(xml, "codeconfirmation", c.CodeConfirmation);
        WriteField(xml, "codefinalisation", c.CodeFinalisation);
        WriteField(xml, "empreinte", c.FingerPrint);
        WriteField(xml, "anneedenaissance", c.AnneeDeNaissance);
        WriteField(xml, "papiercartecolor", c.PapierCarteColor);
        WriteField(xml, "adressederetour", c.AdresseDeRetour);
        WriteField(xml, "watermark", c.Watermark);
        WriteField(xml, "datefinurnevotecorrespondance", c.DateFinUrneVoteCorrespondance);

        WriteRawField(xml, "indicationvoteelectroniqueDE", c.IndicationVoteElectroniqueDE);
        WriteRawField(xml, "indicationvoteelectroniqueFR", c.IndicationVoteElectroniqueFR);
        WriteRawField(xml, "indicationvoteelectroniqueIT", c.IndicationVoteElectroniqueIT);
        WriteRawField(xml, "indicationvoteelectroniqueRM", c.IndicationVoteElectroniqueRM);

        WriteField(xml, "indicationdatefinurnevoteelectroniqueDE", c.IndicationDateFinUrneVoteElectroniqueDE);
        WriteField(xml, "indicationdatefinurnevoteelectroniqueFR", c.IndicationDateFinUrneVoteElectroniqueFR);
        WriteField(xml, "indicationdatefinurnevoteelectroniqueIT", c.IndicationDateFinUrneVoteElectroniqueIT);
        WriteField(xml, "indicationdatefinurnevoteelectroniqueRM", c.IndicationDateFinUrneVoteElectroniqueRM);

        WriteRawField(xml, "informationslegalesDE", c.InformationsLegalesDE);
        WriteRawField(xml, "informationslegalesFR", c.InformationsLegalesFR);
        WriteRawField(xml, "informationslegalesIT", c.InformationsLegalesIT);
        WriteRawField(xml, "informationslegalesRM", c.InformationsLegalesRM);

        WriteRawField(xml, "textVerificationCodesDE", c.TextVerificationCodesDE);
        WriteRawField(xml, "textVerificationCodesFR", c.TextVerificationCodesFR);
        WriteRawField(xml, "textVerificationCodesIT", c.TextVerificationCodesIT);
        WriteRawField(xml, "textVerificationCodesRM", c.TextVerificationCodesRM);

        WriteFreeTexts(xml, c);
        WriteEvotingHelpdeskInfoTexts(xml, c);
        WriteBureauxDeVote(xml, c);
        WriteBureauxDeVoteHorairesOuverture(xml, c);

        WriteEnteteScrutin(xml, c);

        WriteVotations(xml, c);
        WriteElections(xml, c);

        WritePiedpageScrutin(xml);

        xml.WriteEndElement();
    }

    internal void WriteFreeTexts(XmlWriter xml, CarteVote c)
    {
        WriteTexts(xml, "freetextlines", c.FreeTextLines);
    }

    internal void WriteEvotingHelpdeskInfoTexts(XmlWriter xml, CarteVote c)
    {
        WriteTexts(xml, "evotinghelpdeskinfotextlines", c.EvotingHelpdeskInfoTextLines);
    }

    private void WriteTexts(XmlWriter xml, string fieldName, TextLines[] textLines)
    {
        if (textLines == null)
        {
            return;
        }

        bool empty = true;

        foreach (var textLine in textLines)
        {
            if (textLine != null
                && !string.IsNullOrEmpty(textLine.Language)
                && textLine.TextLine != null
                && textLine.TextLine.Length != 0)
            {
                empty = false;
                break;
            }
        }

        if (empty)
        {
            return;
        }

        xml.WriteStartElement(fieldName);

        foreach (var textLine in textLines)
        {
            if (textLine == null || textLine.Language == null || textLine.TextLine == null)
            {
                continue;
            }

            xml.WriteStartElement(textLine.Language.ToLower().Trim());

            int i = 1;
            foreach (string textline in textLine.TextLine)
            {
                WriteRawField(xml, string.Format("textline{0}", i), textline);
                i++;
            }

            xml.WriteEndElement();
        }

        xml.WriteEndElement();
    }

    internal void WriteBureauxDeVote(XmlWriter xml, CarteVote c)
    {
        WriteBureauDeVote(xml, "bureauxdevote", c.BureauxDeVotes);
    }

    private void WriteBureauDeVote(XmlWriter xml, string fieldName, BureauDeVote[] bureauxDeVote)
    {
        if (bureauxDeVote == null)
        {
            return;
        }

        bool empty = true;

        foreach (var bureauDeVote in bureauxDeVote)
        {
            if (bureauDeVote != null
                && !string.IsNullOrEmpty(bureauDeVote.Adresse)
            )
            {
                empty = false;
                break;
            }
        }

        if (empty)
        {
            return;
        }

        xml.WriteStartElement(fieldName);

        foreach (var bureauDeVote in bureauxDeVote)
        {
            if (bureauDeVote.Adresse == null
                || bureauDeVote.Remarque == null)
            {
                continue;
            }

            xml.WriteStartElement("bureaudevote");
            WriteField(xml, "adresse", bureauDeVote.Adresse);
            WriteField(xml, "estaccessiblepersonnemobilitereduite", bureauDeVote.EstAccessiblePersonneMobiliteReduite ? "true" : "false");
            WriteField(xml, "remarque", bureauDeVote.Remarque);
            xml.WriteEndElement();
        }

        xml.WriteEndElement();
    }

    internal void WriteBureauxDeVoteHorairesOuverture(XmlWriter xml, CarteVote c)
    {
        if (c.BureauxDeVoteHorairesOuverture == null)
        {
            return;
        }

        xml.WriteStartElement("bureauxdevotehorairesouverture");

        WriteField(xml, "debut", c.BureauxDeVoteHorairesOuverture.DateDebut);
        WriteField(xml, "fin", c.BureauxDeVoteHorairesOuverture.DateFin);

        xml.WriteEndElement();
    }

    internal void WriteElections(XmlWriter xml, CarteVote e)
    {
        bool hasElection = e.Elections != null;

        if (!hasElection)
        {
            return;
        }

        xml.WriteStartElement("elections");

        WriteElections(xml, e.Elections);

        xml.WriteEndElement();
    }

    private void WriteEnteteScrutin(XmlWriter xml, CarteVote c)
    {
        xml.WriteStartElement("entetescrutin");

        WriteField(xml, "genre", c.Genre);
        WriteField(xml, "nomprenom", c.NomPrenom);
        WriteField(xml, "reference", c.Reference);
        WriteField(xml, "codebarre", c.CodeBarre);
        WriteField(xml, "refelecteurprintstandard", c.RefElecteurPrintStandard);
        WriteField(xml, "papiercartecolor", c.PapierCarteColor);
        WriteField(xml, "cumuldebut", c.ElectionLegendeCumulEmplacementDebut ? "true" : "false");

        xml.WriteEndElement();
    }

    private void WritePiedpageScrutin(XmlWriter xml)
    {
        xml.WriteStartElement("piedpagescrutin");
        WriteField(xml, "numeropage", "XXX");
        xml.WriteEndElement();
    }

    private void WriteElections(XmlWriter xml, List<Election> elections)
    {
        if (elections == null)
        {
            return;
        }

        foreach (var election in elections)
        {
            WriteElection(xml, election);
        }
    }

    private void WriteElection(XmlWriter xml, Election election)
    {
        bool hasVotation = election != null
            && election.Listes != null
            && election.Listes.Count > 0;

        if (!hasVotation)
        {
            return;
        }

        xml.WriteStartElement("electiongravity");

        WriteFieldLanguageLabels(xml, "electiondescription", election.ElectionDescription);
        WriteFieldLanguageLabels(xml, "electiondescriptionshort", election.ElectionDescriptionShort);
        WriteField(xml, "cumul", election.Cumul.ToString());
        WriteField(xml, "centeredtype", election.CenteredType.ToString());
        WriteField(xml, "typeofelection", election.TypeOfElection.ToString());
        WriteField(xml, "pagebreak", election.PageBreak ? "true" : "false");

        foreach (var l in election.Listes)
        {
            WriteListe(xml, l);
        }

        xml.WriteEndElement();
    }

    private void WriteListe(XmlWriter xml, Liste v)
    {
        xml.WriteStartElement("liste");
        WriteField(xml, "sort", v.Ordre.ToString());
        WriteField(xml, "no", v.No);
        WriteField(xml, "nomprenom", v.NomPrenom);
        WriteFieldLanguageLabels(xml, "listdescription", v.ListDescription);
        WriteFieldLanguageLabels(xml, "listdescriptionshort", v.ListDescriptionShort);
        WriteField(xml, "code1", v.Code1);
        WriteField(xml, "code2", v.Code2);
        WriteField(xml, "listempty", v.ListEmpty ? "true" : "false");
        WriteCandidats(xml, v);
        xml.WriteEndElement();
    }

    private void WriteCandidats(XmlWriter xml, Liste liste)
    {
        bool hasCandiats = liste != null
            && liste.Candidats != null
            && liste.Candidats.Count > 0;

        if (!hasCandiats)
        {
            return;
        }

        foreach (var c in liste.Candidats)
        {
            xml.WriteStartElement("candidat");
            WriteField(xml, "sort", c.Sort.ToString());
            WriteField(xml, "no", c.No);

            if (c.CandidatType == CandidatTypeEnum.CandidatBlanc)
            {
                WriteFieldLanguageLabels(xml, "candidatetext", c.CandidateText);
            }
            else
            {
                WriteField(xml, "nomprenom", c.NomPrenom);
            }

            WriteField(xml, "code1", c.Code1);
            WriteField(xml, "code2", c.Code2);
            WriteField(xml, "code3", c.Code3);
            xml.WriteEndElement();
        }
    }

    internal void WriteVotations(XmlWriter xml, CarteVote c)
    {
        bool hasVotation = c.GroupeVotation != null && c.GroupeVotation.Count > 0;

        if (!hasVotation)
        {
            return;
        }

        xml.WriteStartElement("votations");

        WriteVotationsOverflow(xml, c.GroupeVotation);

        WriteGroupeVotation(xml, c.GroupeVotation);

        xml.WriteEndElement();
    }

    /// <summary>
    /// Ici on écrit un booléen pour dire s'il y a overflow ( = dans le cas de bâle-ville, on affiche les votations en page annexe).
    /// </summary>
    private void WriteVotationsOverflow(XmlWriter xml,
        List<GroupeVotation> groupeVotation)
    {
        int total = 0;
        if (groupeVotation != null)
        {
            foreach (var groupe in groupeVotation)
            {
                total += groupe != null && groupe.Votation != null ? groupe.Votation.Count : 0;
            }
        }

        string votationsoverflow = total > 9 ? "true" : "false";
        WriteField(xml, "votationsoverflow", votationsoverflow);
    }

    private void WriteGroupeVotation(XmlWriter xml, List<GroupeVotation> list)
    {
        bool hasVotation = list != null
            && list.Count > 0;

        if (!hasVotation)
        {
            return;
        }

        xml.WriteStartElement("groupesVotations");

        foreach (var groupeVotation in list)
        {
            WriteVotation(xml, groupeVotation.Votation, groupeVotation.InitiativeContreProjet, groupeVotation);
        }

        xml.WriteEndElement();
    }

    private void WriteVotation(XmlWriter xml, List<Votation> list, bool InitiativeContreProjet, GroupeVotation groupeVotation)
    {
        bool hasVotation = list != null
            && list.Count > 0;

        if (!hasVotation)
        {
            return;
        }

        xml.WriteStartElement("groupeVotation");
        WriteField(xml, "initiativecontreprojet", InitiativeContreProjet ? "true" : "false");
        WriteField(xml, "pagebreak", groupeVotation.PageBreak ? "true" : "false");
        WriteFieldLanguageLabels(xml, "votedescription", groupeVotation.VoteDescription);

        foreach (var v in list)
        {
            xml.WriteStartElement("votation");
            WriteField(xml, "no", v.No);
            WriteField(xml, "grouped", v.Grouped ? "true" : "false");
            WriteField(xml, "istiebreakquestion", v.IsTieBreakQuestion ? "true" : "false");

            //Seul les objets des votations peuvent contenir des tag <b> pour styliser le texte
            //Il faut par conséquent préserver les balises afin qu'elles ne soient pas échapées
            WriteRawField(xml, "objet", v.Objet);
            WriteRawFieldLanguageLabels(xml, "ballotquestion", v.BallotQuestion);
            WriteRawFieldLanguageLabels(xml, "ballotquestiontitle", v.BallotQuestionTitle);

            WriteField(xml, "colspan", "");
            WriteField(xml, "codedeverification", "");
            WriteField(xml, "oui", v.Oui);
            WriteField(xml, "non", v.Non);
            WriteField(xml, "blanc", v.Blanc);
            WriteField(xml, "initiative", v.Initiative);
            WriteField(xml, "contreprojet", v.ContreProjet);

            if (v.Answers != null)
            {
                xml.WriteStartElement("answers");

                foreach (var answer in v.Answers)
                {
                    xml.WriteStartElement("answer");
                    WriteRawFieldLanguageLabels(xml, "answerinfo", answer.AnswerInfo);
                    WriteField(xml, "choicereturncode", answer.ChoiceReturnCode);
                    xml.WriteEndElement();
                }

                xml.WriteEndElement();
            }

            xml.WriteEndElement();
        }
        xml.WriteEndElement();
    }

    private void WriteFieldLanguageLabels(XmlWriter xml, string fieldname, LanguageLabels languageLabels)
    {
        WriteLanguageLabels(xml, fieldname, languageLabels, false);
    }

    private void WriteRawFieldLanguageLabels(XmlWriter xml, string fieldname, LanguageLabels languageLabels)
    {
        WriteLanguageLabels(xml, fieldname, languageLabels, true);
    }

    private void WriteLanguageLabels(XmlWriter xml, string fieldname, LanguageLabels languageLabels, bool rawField)
    {
        if (languageLabels == null)
        {
            return;
        }

        xml.WriteStartElement(fieldname);

        foreach (var entry in languageLabels.Dico)
        {
            string language = entry.Key.ToLower().Trim();
            string label = entry.Value;

            if (rawField)
            {
                WriteRawField(xml, language, label);
            }
            else
            {
                WriteField(xml, language, label);
            }
        }

        xml.WriteEndElement();
    }

    private void WriteField(XmlWriter xml, string fieldname, string value)
    {
        xml.WriteStartElement(fieldname);
        xml.WriteValue(value);
        xml.WriteEndElement();
    }

    public void WriteRawField(XmlWriter xml, string fieldName, string value)
    {
        LogNotWellFormedXmlContent(value);

        xml.WriteStartElement(fieldName);
        //Permet de garder le contenu tel quel comme les balises <b> notamment
        xml.WriteRaw(value);
        xml.WriteEndElement();
    }

    private void LogNotWellFormedXmlContent(string value)
    {
        ///20190221
        ///Cette méthode n'a pas pour but de remplacer des valeurs incorrectes
        ///mais uniquement de contrôler si ce que l'on va écrire est invalide
        ///afin d'avoir une trace plus précise dans les logs en cas d'erreur.
        ///
        ///En principe nous devrions pas obtenir des erreurs car le traitement
        ///du styling en gras (via les balises <b></b>) est traité en amont.

        if (string.IsNullOrEmpty(value))
        {
            return;
        }

        try
        {
            string xml = string.Format("<checkwellformed>{0}</checkwellformed>", value);
            var xmlDocument = new XmlDocument();
            xmlDocument.LoadXml(xml);
        }
        catch (Exception e)
        {
            Logger.Error(ErrorEnum.CarteVoteXmlWriterRawXmlContentNotWellFormed,
                "Exception message: [{0}], Not Well Formed Content XML : [{1}]",
                e.Message, value);
        }
    }
}
