using Impression.Bo.VotingCard;
using Impression.CantonConfiguration.Interfaces;
using Impression.Enums;
using System;
using System.Collections.Generic;
using System.Xml;

namespace Impression.Business.VotingCard;

public class VotingCardXmlWriter
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(VotingCardXmlWriter));

    private readonly int _pageNumberStartAt;
    private readonly int _pagesBannerStart;
    private readonly int _pagesBannerEnd;
    private readonly bool _isDebug;

    private static readonly string TrueKey = "true";
    private static readonly string FalseKey = "false";

    public VotingCardXmlWriter(IVotingCardXmlWriterConfig votingCardXmlWriterConfig, bool isDebug)
    {
        _pageNumberStartAt = votingCardXmlWriterConfig.XslFoPageNumberStartAt;
        _pagesBannerStart = votingCardXmlWriterConfig.XslFoPagesBannerStart;
        _pagesBannerEnd = votingCardXmlWriterConfig.XslFoPagesBannerEnd;
        _isDebug = isDebug;
    }

    public void Begin(XmlWriter xmlWriter)
    {
        xmlWriter.WriteStartDocument();
        xmlWriter.WriteStartElement("scrutin");
        WriteField(xmlWriter, "debug", _isDebug ? TrueKey : FalseKey);
    }

    public void CoverPage(XmlWriter xmlWriter, CoverPage coverPage)
    {
        if (coverPage == null)
        {
            return;
        }

        xmlWriter.WriteStartElement("coverpage");
        WriteField(xmlWriter, "bannerdebut1", coverPage.BannerBeginning1);
        WriteField(xmlWriter, "bannerdebut2", coverPage.BannerBeginning2);
        WriteField(xmlWriter, "bannerfin", coverPage.BannerEnding);
        WriteField(xmlWriter, "nomdufichier", coverPage.EvotingConfigFileName);
        WriteField(xmlWriter, "nombredenveloppe", coverPage.NumberOfEnvelope);
        WriteField(xmlWriter, "application", coverPage.Application);
        WriteField(xmlWriter, "datedeproduction", coverPage.ProductionDate);
        WriteField(xmlWriter, "heuredeproduction", coverPage.ProductionHour);
        WriteField(xmlWriter, "media", coverPage.Media);
        WriteField(xmlWriter, "nombredecopie", coverPage.NumberOfCopies);
        WriteField(xmlWriter, "nombredecoteparpage", coverPage.NumberOfPages);
        WriteField(xmlWriter, "typedimpression", coverPage.PrintingType);
        WriteField(xmlWriter, "affranchissement", coverPage.Postage);
        WriteField(xmlWriter, "misesouspli", coverPage.EnvelopeStuffing);
        WriteField(xmlWriter, "commentaire", coverPage.Comment);
        WriteField(xmlWriter, "applicationkern", coverPage.ApplicationKern);
        WriteField(xmlWriter, "typedenveloppe", coverPage.EnvelopeType);
        WriteField(xmlWriter, "traitement", coverPage.Processing);
        WriteField(xmlWriter, "jourdelivraison", coverPage.DeliveryDay);

        // 1 page d'entete recto-verso = 2 pages
        int startAt = _pageNumberStartAt - _pagesBannerStart;
        string evenOrOdd = startAt % 2 == 0 ? "auto-even" : "auto-odd";
        WriteField(xmlWriter, "pagenumberstartat", startAt.ToString());
        WriteField(xmlWriter, "pagenumberstartevenorodd", evenOrOdd);
        WriteField(xmlWriter, "pagenumberbannerstart", _pagesBannerStart.ToString());
        WriteField(xmlWriter, "pagenumberbannerend", _pagesBannerEnd.ToString());

        xmlWriter.WriteEndElement();
    }

    public void End(XmlWriter xmlWriter)
    {
        xmlWriter.WriteEndElement();
        xmlWriter.WriteEndDocument();
    }

    public void WriteVotingCard(XmlWriter xmlWriter, VotingCardLayout votingCard)
    {
        xmlWriter.WriteStartElement("electeur");
        WriteField(xmlWriter, "voterType", votingCard.VoterType.ToString());

        WriteField(xmlWriter, "position", votingCard.VoterPosition.ToString());
        WriteField(xmlWriter, "firstpageindexrecordabraxas", votingCard.FirstPageIndexRecordAbraxas);
        WriteField(xmlWriter, "remainingpagesindexrecordabraxas", votingCard.RemainingPagesIndexRecordAbraxas);
        WriteField(xmlWriter, "firstpageindexrecordbaumer", votingCard.FirstPageIndexRecordBaumer);
        WriteField(xmlWriter, "remainingpagesindexrecordbaumer", votingCard.RemainingPagesIndexRecordBaumer);
        WriteField(xmlWriter, "courtesyTitle", votingCard.CourtesyTitle);
        WriteField(xmlWriter, "lastNameFirstName", votingCard.LastNameFirstName);
        WriteField(xmlWriter, "adresse1", votingCard.AddressSpace1);
        WriteField(xmlWriter, "adresse2", votingCard.AddressSpace2);
        WriteField(xmlWriter, "adresse3", votingCard.AddressSpace3);
        WriteField(xmlWriter, "adresse4", votingCard.AddressSpace4);
        WriteField(xmlWriter, "adresse5", votingCard.AddressSpace5);
        WriteField(xmlWriter, "adresse6", votingCard.AddressSpace6);
        WriteField(xmlWriter, "adresse7", votingCard.AddressSpace7);
        WriteField(xmlWriter, "ppnpa", votingCard.ZipCodeMunicipalityName);
        WriteField(xmlWriter, "municipalityName", votingCard.MunicipalityName);
        //On affiche le code qui est espacé
        WriteField(xmlWriter, "refelecteurprintstandard", votingCard.VotingCardIdFormatted);
        WriteField(xmlWriter, "voteridentification", votingCard.VoterIdentification);
        WriteField(xmlWriter, "droits", votingCard.Authorizations);
        WriteField(xmlWriter, "datescrutin", votingCard.ContestDate);
        WriteField(xmlWriter, "datescrutinddmmyyyy", votingCard.ContestDate_DD_MM_YYYY);
        WriteField(xmlWriter, "datescrutinddmmmmyyyyde", votingCard.ContestDate_DD_MMMM_YYYY_DE);
        WriteField(xmlWriter, "datesheuresouvertureurneelectroniquefr", votingCard.StartDateEvoteFr);
        WriteField(xmlWriter, "datesheuresouvertureurneelectroniquede", votingCard.StartDateEvoteDe);
        WriteField(xmlWriter, "scrutindutitre", votingCard.ContestOfFrDe);
        WriteField(xmlWriter, "fileimagedir", votingCard.FileImageDir);
        WriteField(xmlWriter, "imageMunicipality", votingCard.ImageMunicipality);
        WriteField(xmlWriter, "imagecanton", votingCard.ImageCanton);
        WriteField(xmlWriter, "imageallerpriority", votingCard.ImageOutgoingMailPriority);
        WriteField(xmlWriter, "imageretourpriority", votingCard.ImageReturnMailPriority);
        WriteField(xmlWriter, "imageDatamatrixFileOutgoingMail", votingCard.ImageDatamatrixFileOutgoingMail);
        WriteField(xmlWriter, "imageDatamatrixFileReturnMail", votingCard.ImageDatamatrixFileReturnMail);
        WriteField(xmlWriter, "imagearrow", votingCard.ImageArrow);

        WriteField(xmlWriter, "imagecodedinitialisation", votingCard.ImageStartVotingKey);
        WriteField(xmlWriter, "imagecodedeconfirmation", votingCard.ImageBallotCastingKey);
        WriteField(xmlWriter, "imagecodedefinalisation", votingCard.ImageVoteCastReturnCode);
        WriteField(xmlWriter, "imagecodedeverification", votingCard.ImageChoiceReturnCode);

        WriteField(xmlWriter, "codebarre", votingCard.Barcode128);
        WriteField(xmlWriter, "adresseguichet", votingCard.EvotingWebSite);
        WriteField(xmlWriter, "codevalidation", votingCard.StartVotingKey);
        WriteField(xmlWriter, "codeconfirmation", votingCard.BallotCastingKey);
        WriteField(xmlWriter, "codefinalisation", votingCard.VoteCastReturnCode);
        WriteField(xmlWriter, "empreinte", votingCard.FingerPrint);
        WriteField(xmlWriter, "anneedenaissance", votingCard.DateOfBirth);
        WriteField(xmlWriter, "adressederetour", votingCard.ReturnAddress);
        WriteField(xmlWriter, "watermark", votingCard.Watermark);
        WriteField(xmlWriter, "datefinurnevotecorrespondance", votingCard.EndDatePostalVote);

        WriteRawField(xmlWriter, "evotinginstructionstextde", votingCard.EvotingInstructionsTextDe);
        WriteRawField(xmlWriter, "evotinginstructionstextfr", votingCard.EvotingInstructionsTextFr);
        WriteRawField(xmlWriter, "evotinginstructionstextit", votingCard.EvotingInstructionsTextIt);
        WriteRawField(xmlWriter, "evotinginstructionstextrm", votingCard.EvotingInstructionsTextRm);

        WriteField(xmlWriter, "evotingopeninghourstextde", votingCard.EvotingOpeningHoursTextDe);
        WriteField(xmlWriter, "evotingopeninghourstextfr", votingCard.EvotingOpeningHoursTextFr);
        WriteField(xmlWriter, "evotingopeninghourstextit", votingCard.EvotingOpeningHoursTextIt);
        WriteField(xmlWriter, "evotingopeninghourstextrm", votingCard.EvotingOpeningHoursTextRm);

        WriteRawField(xmlWriter, "textLegalInformationDE", votingCard.TextLegalInformationDE);
        WriteRawField(xmlWriter, "textLegalInformationFR", votingCard.TextLegalInformationFR);
        WriteRawField(xmlWriter, "textLegalInformationIT", votingCard.TextLegalInformationIT);
        WriteRawField(xmlWriter, "textLegalInformationRM", votingCard.TextLegalInformationRM);

        WriteRawField(xmlWriter, "textChoiceReturnCodesDE", votingCard.TextChoiceReturnCodesDE);
        WriteRawField(xmlWriter, "textChoiceReturnCodesFR", votingCard.TextChoiceReturnCodesFR);
        WriteRawField(xmlWriter, "textChoiceReturnCodesIT", votingCard.TextChoiceReturnCodesIT);
        WriteRawField(xmlWriter, "textChoiceReturnCodesRM", votingCard.TextChoiceReturnCodesRM);

        WriteFreeTexts(xmlWriter, votingCard);
        WriteEvotingHelpdeskInfoTexts(xmlWriter, votingCard);
        WritePollingStations(xmlWriter, votingCard);
        WritePollingStationsOpeningHours(xmlWriter, votingCard);

        WriteHeader(xmlWriter, votingCard);

        WriteVotes(xmlWriter, votingCard);
        WriteElections(xmlWriter, votingCard);

        WriteFooter(xmlWriter);

        xmlWriter.WriteEndElement();
    }

    internal void WriteFreeTexts(XmlWriter xmlWriter, VotingCardLayout votingCard)
    {
        WriteTexts(xmlWriter, "freetextlines", votingCard.FreeTextLines);
    }

    internal void WriteEvotingHelpdeskInfoTexts(XmlWriter xmlWriter, VotingCardLayout votingCard)
    {
        WriteTexts(xmlWriter, "evotinghelpdeskinfotextlines", votingCard.EvotingHelpdeskInfoTextLines);
    }

    private void WriteTexts(XmlWriter xmlWriter, string fieldName, TextLines[] textLines)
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

        xmlWriter.WriteStartElement(fieldName);

        foreach (var textLine in textLines)
        {
            if (textLine == null || textLine.Language == null || textLine.TextLine == null)
            {
                continue;
            }

            xmlWriter.WriteStartElement(textLine.Language.ToLower().Trim());

            int i = 1;
            foreach (string textline in textLine.TextLine)
            {
                WriteRawField(xmlWriter, string.Format("textline{0}", i), textline);
                i++;
            }

            xmlWriter.WriteEndElement();
        }

        xmlWriter.WriteEndElement();
    }

    internal void WritePollingStations(XmlWriter xmlWriter, VotingCardLayout votingCard)
    {
        WritePollingStations(xmlWriter, "pollingStations", votingCard.PollingStations);
    }

    private void WritePollingStations(
        XmlWriter xmlWriter,
        string fieldName,
        PollingStation[] pollingStations)
    {
        if (pollingStations == null)
        {
            return;
        }

        bool empty = true;

        foreach (var pollingStation in pollingStations)
        {
            if (pollingStation != null
                && !string.IsNullOrEmpty(pollingStation.Address)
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

        xmlWriter.WriteStartElement(fieldName);

        foreach (var pollingStation in pollingStations)
        {
            if (pollingStation.Address == null
                || pollingStation.AdditionalRemark == null)
            {
                continue;
            }

            xmlWriter.WriteStartElement("pollingStation");
            WriteField(xmlWriter, "address", pollingStation.Address);
            WriteField(xmlWriter, "isAccessibleToPeopleWithReducedMobility", pollingStation.IsAccessibleToPeopleWithReducedMobility ? TrueKey : FalseKey);
            WriteField(xmlWriter, "additionalRemark", pollingStation.AdditionalRemark);
            xmlWriter.WriteEndElement();
        }

        xmlWriter.WriteEndElement();
    }

    internal void WritePollingStationsOpeningHours(
        XmlWriter xmlWriter,
        VotingCardLayout votingCard)
    {
        if (votingCard.PollingStationsOpeningHours == null)
        {
            return;
        }

        xmlWriter.WriteStartElement("pollingStationsOpeningHours");

        WriteField(xmlWriter, "startDateTime", votingCard.PollingStationsOpeningHours.StartDateTime);
        WriteField(xmlWriter, "endDateTime", votingCard.PollingStationsOpeningHours.EndDateTime);

        xmlWriter.WriteEndElement();
    }

    internal void WriteElections(
        XmlWriter xmlWriter,
        VotingCardLayout votingCard)
    {
        bool hasElection = votingCard.Elections.Count > 0;

        if (!hasElection)
        {
            return;
        }

        xmlWriter.WriteStartElement("elections");

        WriteElections(xmlWriter, votingCard.Elections);

        xmlWriter.WriteEndElement();
    }

    private void WriteHeader(
        XmlWriter xmlWriter,
        VotingCardLayout votingCard)
    {
        xmlWriter.WriteStartElement("entetescrutin");

        WriteField(xmlWriter, "courtesyTitle", votingCard.CourtesyTitle);
        WriteField(xmlWriter, "lastNameFirstName", votingCard.LastNameFirstName);
        WriteField(xmlWriter, "voteridentification", votingCard.VoterIdentification);
        WriteField(xmlWriter, "codebarre", votingCard.Barcode128);
        WriteField(xmlWriter, "refelecteurprintstandard", votingCard.VotingCardIdFormatted);
        WriteField(xmlWriter, "cumuldebut", votingCard.HasElectionLabelAccumulationStartZone ? TrueKey : FalseKey);

        xmlWriter.WriteEndElement();
    }

    private void WriteFooter(XmlWriter xmlWriter)
    {
        xmlWriter.WriteStartElement("piedpagescrutin");
        WriteField(xmlWriter, "numeropage", "XXX");
        xmlWriter.WriteEndElement();
    }

    private void WriteElections(XmlWriter xmlWriter, List<Election> elections)
    {
        if (elections == null)
        {
            return;
        }

        foreach (var election in elections)
        {
            WriteElection(xmlWriter, election);
        }
    }

    private void WriteElection(XmlWriter xmlWriter, Election election)
    {
        bool hasElection = election != null
            && election.Lists != null
            && election.Lists.Count > 0;

        if (!hasElection)
        {
            return;
        }

        xmlWriter.WriteStartElement("electiondis");

        WriteFieldLanguageLabels(xmlWriter, "electiondescription", election.ElectionDescription);
        WriteFieldLanguageLabels(xmlWriter, "electiondescriptionshort", election.ElectionDescriptionShort);
        WriteField(xmlWriter, "cumul", election.Accumulation.ToString());
        WriteField(xmlWriter, "centeredtype", election.CenteredType.ToString());
        WriteField(xmlWriter, "typeofelection", election.TypeOfElection.ToString());
        WriteField(xmlWriter, "pagebreak", election.PageBreak ? TrueKey : FalseKey);

        foreach (var electoralList in election.Lists)
        {
            WriteElectoralList(xmlWriter, electoralList);
        }

        xmlWriter.WriteEndElement();
    }

    private void WriteElectoralList(XmlWriter xmlWriter, ElectoralList electoralList)
    {
        xmlWriter.WriteStartElement("liste");
        WriteField(xmlWriter, "sort", electoralList.OrderOfPrecedence.ToString());
        WriteField(xmlWriter, "no", electoralList.IndentureNumber);
        WriteFieldLanguageLabels(xmlWriter, "listdescription", electoralList.ListDescription);
        WriteFieldLanguageLabels(xmlWriter, "listdescriptionshort", electoralList.ListDescriptionShort);
        WriteField(xmlWriter, "code1", electoralList.Code1);
        WriteField(xmlWriter, "code2", electoralList.Code2);
        WriteField(xmlWriter, "listempty", electoralList.IsListEmpty ? TrueKey : FalseKey);
        WriteCandidates(xmlWriter, electoralList);
        xmlWriter.WriteEndElement();
    }

    private void WriteCandidates(XmlWriter xml, ElectoralList electoralList)
    {
        bool hasCandiats = electoralList != null
            && electoralList.Candidates != null
            && electoralList.Candidates.Count > 0;

        if (!hasCandiats)
        {
            return;
        }

        foreach (var candidate in electoralList.Candidates)
        {
            xml.WriteStartElement("candidat");
            WriteField(xml, "sort", candidate.Sort.ToString());
            WriteField(xml, "no", candidate.ReferenceOnPosition);
            WriteField(xml, "candidatetype", candidate.CandidateType.ToString());

            if (candidate.CandidateType == CandidateType.EmptyCandidate)
            {
                WriteFieldLanguageLabels(xml, "candidatetext", candidate.CandidateText);
            }
            else
            {
                WriteField(xml, "lastNameFirstName", candidate.FamilyNameCallName);
            }

            WriteField(xml, "code1", candidate.Code1);
            WriteField(xml, "code2", candidate.Code2);
            WriteField(xml, "code3", candidate.Code3);
            xml.WriteEndElement();
        }
    }

    internal void WriteVotes(XmlWriter xmlWriter, VotingCardLayout votingCard)
    {
        bool hasVote = votingCard.Votes.Count > 0;

        if (!hasVote)
        {
            return;
        }

        xmlWriter.WriteStartElement("votations");

        WriteVotesOverflow(xmlWriter, votingCard.Votes);

        WriteVotes(xmlWriter, votingCard.Votes);

        xmlWriter.WriteEndElement();
    }

    /// <summary>
    /// Ici on écrit un booléen pour dire s'il y a overflow ( = dans le cas de bâle-ville, on affiche les votations en page annexe).
    /// </summary>
    private void WriteVotesOverflow(
        XmlWriter xmlWriter,
        List<Vote> votes)
    {
        int total = 0;
        if (votes != null)
        {
            foreach (var vote in votes)
            {
                total += vote != null && vote.Questions != null ? vote.Questions.Count : 0;
            }
        }

        string votesOverflow = total > 9 ? TrueKey : FalseKey;
        WriteField(xmlWriter, "votationsoverflow", votesOverflow);
    }

    private void WriteVotes(XmlWriter xmlWriter, List<Vote> votes)
    {
        bool hasVote = votes != null
            && votes.Count > 0;

        if (!hasVote)
        {
            return;
        }

        xmlWriter.WriteStartElement("groupesVotations");

        foreach (var vote in votes)
        {
            WriteVote(xmlWriter, vote.Questions, vote.HasInitiativeOrCounterProposal, vote);
        }

        xmlWriter.WriteEndElement();
    }

    private void WriteVote(
        XmlWriter xmlWriter,
        List<Question> questions,
        bool hasInitiativeAndCounterProject,
        Vote vote)
    {
        bool hasQuestion = questions != null
            && questions.Count > 0;

        if (!hasQuestion)
        {
            return;
        }

        xmlWriter.WriteStartElement("groupeVotation");
        WriteField(xmlWriter, "initiativecontreprojet", hasInitiativeAndCounterProject ? TrueKey : FalseKey);
        WriteField(xmlWriter, "pagebreak", vote.PageBreak ? TrueKey : FalseKey);
        WriteFieldLanguageLabels(xmlWriter, "votedescription", vote.Description);

        foreach (var question in questions)
        {
            xmlWriter.WriteStartElement("votation");
            WriteField(xmlWriter, "no", question.Number);
            WriteField(xmlWriter, "grouped", question.IsGrouped ? TrueKey : FalseKey);
            WriteField(xmlWriter, "istiebreakquestion", question.IsTieBreakQuestion ? TrueKey : FalseKey);

            //Seul les objets des votations peuvent contenir des tag <b> pour styliser le texte
            //Il faut par conséquent préserver les balises afin qu'elles ne soient pas échapées
            WriteRawField(xmlWriter, "objet", question.BallotQuestionFr);
            WriteRawFieldLanguageLabels(xmlWriter, "ballotquestion", question.BallotQuestion);
            WriteRawFieldLanguageLabels(xmlWriter, "ballotquestiontitle", question.BallotQuestionTitle);

            WriteField(xmlWriter, "colspan", "");
            WriteField(xmlWriter, "codedeverification", "");
            WriteField(xmlWriter, "oui", question.Yes);
            WriteField(xmlWriter, "non", question.No);
            WriteField(xmlWriter, "blanc", question.Blank);
            WriteField(xmlWriter, "initiative", question.Initiative);
            WriteField(xmlWriter, "contreprojet", question.CounterProposal);

            if (question.Answers != null)
            {
                xmlWriter.WriteStartElement("answers");

                foreach (var answer in question.Answers)
                {
                    xmlWriter.WriteStartElement("answer");
                    WriteRawFieldLanguageLabels(xmlWriter, "answerinfo", answer.AnswerLabel);
                    WriteField(xmlWriter, "choicereturncode", answer.ChoiceReturnCode);
                    xmlWriter.WriteEndElement();
                }

                xmlWriter.WriteEndElement();
            }

            xmlWriter.WriteEndElement();
        }
        xmlWriter.WriteEndElement();
    }

    private void WriteFieldLanguageLabels(
        XmlWriter xmlWriter,
        string fieldName,
        LanguageLabels languageLabels)
    {
        WriteLanguageLabels(xmlWriter, fieldName, languageLabels, false);
    }

    private void WriteRawFieldLanguageLabels(
        XmlWriter xmlWriter,
        string fieldName,
        LanguageLabels languageLabels)
    {
        WriteLanguageLabels(xmlWriter, fieldName, languageLabels, true);
    }

    private void WriteLanguageLabels(
        XmlWriter xmlWriter,
        string fieldName,
        LanguageLabels languageLabels,
        bool writeRawField)
    {
        if (languageLabels == null)
        {
            return;
        }

        xmlWriter.WriteStartElement(fieldName);

        foreach (var entry in languageLabels.LanguageValuesDictionary)
        {
            string language = entry.Key.ToLower().Trim();
            string label = entry.Value;

            if (writeRawField)
            {
                WriteRawField(xmlWriter, language, label);
            }
            else
            {
                WriteField(xmlWriter, language, label);
            }
        }

        xmlWriter.WriteEndElement();
    }

    private void WriteField(XmlWriter xmlWriter, string fieldName, string value)
    {
        xmlWriter.WriteStartElement(fieldName);
        xmlWriter.WriteValue(value);
        xmlWriter.WriteEndElement();
    }

    public void WriteRawField(XmlWriter xmlWriter, string fieldName, string value)
    {
        LogNotWellFormedXmlContent(value);

        xmlWriter.WriteStartElement(fieldName);
        //Permet de garder le contenu tel quel comme les balises <b> notamment
        xmlWriter.WriteRaw(value);
        xmlWriter.WriteEndElement();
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
        catch (Exception exception)
        {
            Logger.Error(Error.VotingCardXmlWriterRawXmlContentNotWellFormed,
                "Exception message: [{0}], Not Well Formed Content XML : [{1}]",
                exception.Message, value);
        }
    }
}
