// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Contest;
using Impression.Enums;
using System.IO;
using System.Security;
using System.Xml;
using System.Xml.Schema;

namespace Impression.Business.EvotingConfig.Votes;

public class BallotQuestionFormatter
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(BallotQuestionFormatter));

    private readonly XmlSchema _xmlSchema;

    private readonly object thisLock = new();

    public BallotQuestionFormatter(XmlSchema xmlSchema)
    {
        _xmlSchema = xmlSchema;
    }

    /// <summary>
    /// Permet de transformer les caractères spéciaux XML (" & ' < >) en entité
    /// (&quot; &amp; &apos; &lt; &gt;) ainsi que de préserver les balises <b></b>
    /// et <strong></strong> pour permettre la mise en gras au niveau de la
    /// présentation.
    /// </summary>
    /// <param name="contest"></param>
    public void Transform(ContestBo contest)
    {
        if (contest == null)
        {
            return;
        }

        Transform(contest.Questions);
    }

    private void Transform(QuestionBo[] questions)
    {
        if (questions == null)
        {
            return;
        }

        foreach (var question in questions)
        {
            Transform(question);
        }
    }

    private void Transform(QuestionBo question)
    {
        if (question == null)
        {
            return;
        }

        question.BallotQuestionFr = Transform(question.BallotQuestionFr);

        Transform(question.BallotQuestionTitle);
        Transform(question.BallotQuestion);
    }

    private void Transform(LabelLanguageValueBo[] labelsLanguageValue)
    {
        if (labelsLanguageValue == null)
        {
            return;
        }

        foreach (var labelLanguageValue in labelsLanguageValue)
        {
            Transform(labelLanguageValue);
        }
    }

    private void Transform(LabelLanguageValueBo labelLanguageValue)
    {
        if (labelLanguageValue == null)
        {
            return;
        }

        labelLanguageValue.Value = Transform(labelLanguageValue.Value);
    }

    public string Transform(string nonFormattedXml)
    {
        if (string.IsNullOrEmpty(nonFormattedXml))
        {
            return nonFormattedXml;
        }

        string result = nonFormattedXml;

        result = TransformSpecialCharsToXMLEntities(result);
        result = PreserveBoldTag(result);
        XmlValid(result);

        return result;
    }

    private string TransformSpecialCharsToXMLEntities(string invalidXml)
    {
        if (string.IsNullOrEmpty(invalidXml))
        {
            return invalidXml;
        }

        string result = SecurityElement.Escape(invalidXml);
        return result;
    }

    private string PreserveBoldTag(string xml)
    {
        if (string.IsNullOrEmpty(xml))
        {
            return xml;
        }

        string result = xml;
        result = result.Replace("&lt;b&gt;", "<b>");
        result = result.Replace("&lt;/b&gt;", "</b>");
        result = result.Replace("&lt;strong&gt;", "<strong>");
        result = result.Replace("&lt;/strong&gt;", "</strong>");
        return result;
    }

    private void XmlValid(string xml)
    {
        //20170608
        // Il est indispensable de locker pour éviter des erreurs lié au multithreading
        lock (thisLock)
        {
            using var memoryStream = new MemoryStream();
            using var xmlWriter = XmlWriter.Create(memoryStream);
            xmlWriter.WriteStartElement("BallotQuestionFormatted");
            xmlWriter.WriteRaw(xml);
            xmlWriter.WriteEndElement();
            xmlWriter.Flush();

            var settings = new XmlReaderSettings();

            if (_xmlSchema == null)
            {
                Logger.Debug("[ContestXmlEntitiesAndStylingTransformer XmlValid schema is null]");
            }

            if (_xmlSchema != null)
            {
                settings.Schemas.Add(_xmlSchema);
                settings.ValidationType = ValidationType.Schema;
            }

            memoryStream.Position = 0;

            using var xmlReader = XmlReader.Create(memoryStream, settings);
            var xmlDocument = new XmlDocument();

            try
            {
                xmlDocument.Load(xmlReader);
            }
            catch (XmlException xmlException)
            {
                Logger.Error(Error.ContestXmlEntitiesAndStylingTransformerXmlValidNotWellFormedException,
                    "Exception Message : [{0}], Xml content : [{1}]",
                    xmlException.Message, xml);
            }
            catch (XmlSchemaValidationException xmlSchemaValidationException)
            {
                Logger.Error(Error.ContestXmlEntitiesAndStylingTransformerXmlValidXsdValidationFailed,
                    "Exception Message : [{0}], Xml content : [{1}]",
                    xmlSchemaValidationException.Message, xml);
            }
        }
    }
}
