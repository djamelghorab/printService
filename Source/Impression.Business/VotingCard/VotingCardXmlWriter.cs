// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.VotingCard;
using Impression.Enums;
using Impression.Extensions;
using System;
using System.Collections.Generic;
using System.Xml;

namespace Impression.Business.VotingCard;

public class VotingCardXmlWriter
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(VotingCardXmlWriter));

    private readonly bool _isDebug;

    private static readonly string TrueKey = "true";
    private static readonly string FalseKey = "false";

    public VotingCardXmlWriter(bool isDebug)
    {
        _isDebug = isDebug;
    }

    public void Begin(XmlWriter xmlWriter)
    {
        xmlWriter.WriteStartDocument();
        xmlWriter.WriteStartElement("VotingCards");
        WriteField(xmlWriter, "Debug", _isDebug ? TrueKey : FalseKey);
    }

    public void End(XmlWriter xmlWriter)
    {
        xmlWriter.WriteEndElement();
        xmlWriter.WriteEndDocument();
    }

    public void WriteVotingCard(XmlWriter xmlWriter, VotingCardLayout votingCard)
    {
        xmlWriter.WriteStartElement("VotingCard");

        WriteField(xmlWriter, "VoterPosition", votingCard.VoterPosition.ToString());
        WriteField(xmlWriter, "FirstPageIndexRecordAbraxas", votingCard.FirstPageIndexRecordAbraxas);
        WriteField(xmlWriter, "RemainingPagesIndexRecordAbraxas", votingCard.RemainingPagesIndexRecordAbraxas);
        WriteField(xmlWriter, "FirstPageIndexRecordBaumer", votingCard.FirstPageIndexRecordBaumer);
        WriteField(xmlWriter, "RemainingPagesIndexRecordBaumer", votingCard.RemainingPagesIndexRecordBaumer);
        WriteField(xmlWriter, "CourtesyTitle", votingCard.CourtesyTitle);
        WriteField(xmlWriter, "LastNameFirstName", votingCard.LastNameFirstName);
        WriteField(xmlWriter, "AddressSpace1", votingCard.AddressSpace1);
        WriteField(xmlWriter, "AddressSpace2", votingCard.AddressSpace2);
        WriteField(xmlWriter, "AddressSpace3", votingCard.AddressSpace3);
        WriteField(xmlWriter, "AddressSpace4", votingCard.AddressSpace4);
        WriteField(xmlWriter, "AddressSpace5", votingCard.AddressSpace5);
        WriteField(xmlWriter, "AddressSpace6", votingCard.AddressSpace6);
        WriteField(xmlWriter, "AddressSpace7", votingCard.AddressSpace7);
        WriteField(xmlWriter, "ZipCodeMunicipalityName", votingCard.ZipCodeMunicipalityName);
        WriteField(xmlWriter, "MunicipalityName", votingCard.MunicipalityName);
        WriteField(xmlWriter, "VotingCardIdFormatted", votingCard.VotingCardIdFormatted);
        WriteField(xmlWriter, "VoterIdentification", votingCard.VoterIdentification);
        WriteField(xmlWriter, "LanguageOfCorrespondance", votingCard.LanguageOfCorrespondance.ToIsoString());
        WriteField(xmlWriter, "ContestDate", votingCard.ContestDate);
        WriteField(xmlWriter, "ContestDate_DD_MM_YYYY", votingCard.ContestDate_DD_MM_YYYY);
        WriteField(xmlWriter, "ContestDate_DD_MMMM_YYYY_DE", votingCard.ContestDate_DD_MMMM_YYYY_DE);
        WriteField(xmlWriter, "StartDateEvoteFr", votingCard.StartDateEvoteFr);
        WriteField(xmlWriter, "StartDateEvoteDe", votingCard.StartDateEvoteDe);
        WriteField(xmlWriter, "ContestOfFrDe", votingCard.ContestOfFrDe);
        WriteField(xmlWriter, "FileImageDir", votingCard.FileImageDir);
        WriteField(xmlWriter, "ImageMunicipality", votingCard.ImageMunicipality);
        WriteField(xmlWriter, "ImageCanton", votingCard.ImageCanton);
        WriteField(xmlWriter, "ImageOutgoingMailPriority", votingCard.ImageOutgoingMailPriority);
        WriteField(xmlWriter, "ImageReturnMailPriority", votingCard.ImageReturnMailPriority);
        WriteField(xmlWriter, "ImageDatamatrixFileOutgoingMail", votingCard.ImageDatamatrixFileOutgoingMail);
        WriteField(xmlWriter, "ImageDatamatrixFileReturnMail", votingCard.ImageDatamatrixFileReturnMail);

        WriteField(xmlWriter, "ImageStartVotingKey", votingCard.ImageStartVotingKey);
        WriteField(xmlWriter, "ImageBallotCastingKey", votingCard.ImageBallotCastingKey);
        WriteField(xmlWriter, "ImageVoteCastReturnCode", votingCard.ImageVoteCastReturnCode);
        WriteField(xmlWriter, "ImageChoiceReturnCode", votingCard.ImageChoiceReturnCode);

        WriteField(xmlWriter, "Barcode128", votingCard.Barcode128);
        WriteField(xmlWriter, "EvotingWebSite", votingCard.EvotingWebSite);
        WriteField(xmlWriter, "StartVotingKey", votingCard.StartVotingKey);
        WriteField(xmlWriter, "BallotCastingKey", votingCard.BallotCastingKey);
        WriteField(xmlWriter, "VoteCastReturnCode", votingCard.VoteCastReturnCode);
        WriteField(xmlWriter, "FingerPrint", votingCard.FingerPrint);
        WriteField(xmlWriter, "ReturnAddress", votingCard.ReturnAddress);
        WriteField(xmlWriter, "TextFooter", votingCard.TextFooter);
        WriteField(xmlWriter, "EndDatePostalVote", votingCard.EndDatePostalVote);

        WriteFieldLanguageLabels(xmlWriter, "EvotingInstructionsText", votingCard.EvotingInstructionsText);
        WriteFieldLanguageLabels(xmlWriter, "EvotingOpeningHoursText", votingCard.EvotingOpeningHoursText);

        WriteRawField(xmlWriter, "TextLegalInformationDE", votingCard.TextLegalInformationDE);
        WriteRawField(xmlWriter, "TextLegalInformationFR", votingCard.TextLegalInformationFR);
        WriteRawField(xmlWriter, "TextLegalInformationIT", votingCard.TextLegalInformationIT);
        WriteRawField(xmlWriter, "TextLegalInformationRM", votingCard.TextLegalInformationRM);

        WriteRawField(xmlWriter, "TextChoiceReturnCodesDE", votingCard.TextChoiceReturnCodesDE);
        WriteRawField(xmlWriter, "TextChoiceReturnCodesFR", votingCard.TextChoiceReturnCodesFR);
        WriteRawField(xmlWriter, "TextChoiceReturnCodesIT", votingCard.TextChoiceReturnCodesIT);
        WriteRawField(xmlWriter, "TextChoiceReturnCodesRM", votingCard.TextChoiceReturnCodesRM);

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
        WriteTexts(xmlWriter, "FreeTextLines", votingCard.FreeTextLines);
    }

    internal void WriteEvotingHelpdeskInfoTexts(XmlWriter xmlWriter, VotingCardLayout votingCard)
    {
        WriteTexts(xmlWriter, "EvotingHelpdeskInfoTextLines", votingCard.EvotingHelpdeskInfoTextLines);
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
                WriteRawField(xmlWriter, string.Format("TextLine{0}", i), textline);
                i++;
            }

            xmlWriter.WriteEndElement();
        }

        xmlWriter.WriteEndElement();
    }

    internal void WritePollingStations(XmlWriter xmlWriter, VotingCardLayout votingCard)
    {
        WritePollingStations(xmlWriter, "PollingStations", votingCard.PollingStations);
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

            xmlWriter.WriteStartElement("PollingStation");
            WriteField(xmlWriter, "Address", pollingStation.Address);
            WriteField(xmlWriter, "IsAccessibleToPeopleWithReducedMobility", pollingStation.IsAccessibleToPeopleWithReducedMobility ? TrueKey : FalseKey);
            WriteField(xmlWriter, "AdditionalRemark", pollingStation.AdditionalRemark);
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

        xmlWriter.WriteStartElement("PollingStationsOpeningHours");

        WriteField(xmlWriter, "StartDateTime", votingCard.PollingStationsOpeningHours.StartDateTime);
        WriteField(xmlWriter, "EndDateTime", votingCard.PollingStationsOpeningHours.EndDateTime);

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

        xmlWriter.WriteStartElement("Elections");

        WriteElections(xmlWriter, votingCard.Elections);

        xmlWriter.WriteEndElement();
    }

    private void WriteHeader(
        XmlWriter xmlWriter,
        VotingCardLayout votingCard)
    {
        xmlWriter.WriteStartElement("ContestHeader");

        WriteField(xmlWriter, "CourtesyTitle", votingCard.CourtesyTitle);
        WriteField(xmlWriter, "LastNameFirstName", votingCard.LastNameFirstName);
        WriteField(xmlWriter, "VoterIdentification", votingCard.VoterIdentification);
        WriteField(xmlWriter, "Barcode128", votingCard.Barcode128);
        WriteField(xmlWriter, "VotingCardIdFormatted", votingCard.VotingCardIdFormatted);

        xmlWriter.WriteEndElement();
    }

    private void WriteFooter(XmlWriter xmlWriter)
    {
        xmlWriter.WriteStartElement("ContestFooter");
        WriteField(xmlWriter, "PageNumber", "XXX");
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

        xmlWriter.WriteStartElement("Election");

        WriteFieldLanguageLabels(xmlWriter, "ElectionDescription", election.ElectionDescription);
        WriteFieldLanguageLabels(xmlWriter, "ElectionDescriptionShort", election.ElectionDescriptionShort);
        WriteField(xmlWriter, "Accumulation", election.Accumulation.ToString());
        WriteField(xmlWriter, "CenteredType", election.CenteredType.ToString());
        WriteField(xmlWriter, "TypeOfElection", election.TypeOfElection.ToString());
        WriteField(xmlWriter, "PageBreak", election.PageBreak ? TrueKey : FalseKey);

        foreach (var electoralList in election.Lists)
        {
            WriteElectoralList(xmlWriter, electoralList);
        }

        xmlWriter.WriteEndElement();
    }

    private void WriteElectoralList(XmlWriter xmlWriter, ElectoralList electoralList)
    {
        xmlWriter.WriteStartElement("ElectoralList");
        WriteField(xmlWriter, "OrderOfPrecedence", electoralList.OrderOfPrecedence.ToString());
        WriteField(xmlWriter, "IndentureNumber", electoralList.IndentureNumber);
        WriteFieldLanguageLabels(xmlWriter, "ListDescription", electoralList.ListDescription);
        WriteFieldLanguageLabels(xmlWriter, "ListDescriptionShort", electoralList.ListDescriptionShort);
        WriteField(xmlWriter, "Code1", electoralList.Code1);
        WriteField(xmlWriter, "Code2", electoralList.Code2);
        WriteField(xmlWriter, "IsListEmpty", electoralList.IsListEmpty ? TrueKey : FalseKey);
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
            xml.WriteStartElement("Candidate");
            WriteField(xml, "Sort", candidate.Sort.ToString());
            WriteField(xml, "ReferenceOnPosition", candidate.ReferenceOnPosition);
            WriteField(xml, "CandidateType", candidate.CandidateType.ToString());
            WriteField(xml, "FamilyNameCallName", candidate.FamilyNameCallName);
            WriteFieldLanguageLabels(xml, "CandidateText", candidate.CandidateText);
            WriteFieldLanguageLabels(xml, "WriteInsText", candidate.WriteInsText);
            WriteField(xml, "Code1", candidate.Code1);
            WriteField(xml, "Code2", candidate.Code2);
            WriteField(xml, "Code3", candidate.Code3);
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

        xmlWriter.WriteStartElement("Votes");

        WriteVotesOverflow(xmlWriter, votingCard.Votes);

        WriteVotes(xmlWriter, votingCard.Votes);

        xmlWriter.WriteEndElement();
    }

    /// <summary>
    /// Here we write a boolean to indicate if there is an overflow (i.e., in the case of BS, we display the votes on a separate page).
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
        WriteField(xmlWriter, "VotesOverflow", votesOverflow);
    }

    private void WriteVotes(XmlWriter xmlWriter, List<Vote> votes)
    {
        bool hasVote = votes != null
            && votes.Count > 0;

        if (!hasVote)
        {
            return;
        }

        xmlWriter.WriteStartElement("VotesGroups");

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

        xmlWriter.WriteStartElement("VoteGroup");
        WriteField(xmlWriter, "HasInitiativeAndCounterProject", hasInitiativeAndCounterProject ? TrueKey : FalseKey);
        WriteField(xmlWriter, "PageBreak", vote.PageBreak ? TrueKey : FalseKey);
        WriteFieldLanguageLabels(xmlWriter, "Description", vote.Description);

        foreach (var question in questions)
        {
            xmlWriter.WriteStartElement("Question");
            WriteField(xmlWriter, "Number", question.Number);
            WriteField(xmlWriter, "IsGrouped", question.IsGrouped ? TrueKey : FalseKey);
            WriteField(xmlWriter, "IsTieBreakQuestion", question.IsTieBreakQuestion ? TrueKey : FalseKey);

            // Only the voting objects can contain <b> tags to style the text
            // Therefore, we need to preserve the tags so that they are not escaped.
            WriteRawField(xmlWriter, "BallotQuestionFr", question.BallotQuestionFr);
            WriteRawFieldLanguageLabels(xmlWriter, "BallotQuestion", question.BallotQuestion);
            WriteRawFieldLanguageLabels(xmlWriter, "BallotQuestionTitle", question.BallotQuestionTitle);

            WriteField(xmlWriter, "Yes", question.Yes);
            WriteField(xmlWriter, "No", question.No);
            WriteField(xmlWriter, "Blank", question.Blank);
            WriteField(xmlWriter, "Initiative", question.Initiative);
            WriteField(xmlWriter, "CounterProposal", question.CounterProposal);

            if (question.Answers != null)
            {
                xmlWriter.WriteStartElement("Answers");

                foreach (var answer in question.Answers)
                {
                    xmlWriter.WriteStartElement("Answer");
                    WriteRawFieldLanguageLabels(xmlWriter, "AnswerLabel", answer.AnswerLabel);
                    WriteField(xmlWriter, "ChoiceReturnCode", answer.ChoiceReturnCode);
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
        // Allows keeping the content as is, including <b> tags, for example.
        xmlWriter.WriteRaw(value);
        xmlWriter.WriteEndElement();
    }

    /// <summary>
    /// This method is not intended to replace incorrect values
    /// but only to check if what we are going to write is valid
    /// in order to have a more accurate trace in the logs in case of an error.
    ///
    /// In principle, we should not encounter errors because the bold styling
    /// (via the <b></b> tags) is handled upstream.
    /// </summary>
    private void LogNotWellFormedXmlContent(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return;
        }

        try
        {
            string xml = string.Format("<CheckWellFormed>{0}</CheckWellFormed>", value);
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
