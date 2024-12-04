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

    private readonly XmlSchema _schema;

    private readonly object thisLock = new();

    public BallotQuestionFormatter(XmlSchema schema)
    {
        _schema = schema;
    }

    /// <summary>
    /// Permet de transformer les caractères spéciaux XML (" & ' < >) en entité
    /// (&quot; &amp; &apos; &lt; &gt;) ainsi que de préserver les balises <b></b>
    /// et <strong></strong> pour permettre la mise en gras au niveau de la
    /// présentation.
    /// </summary>
    /// <param name="scrutin"></param>
    public void Transform(ContestBo scrutin)
    {
        if (scrutin == null)
        {
            return;
        }

        Transform(scrutin.Votations);
    }

    private void Transform(VoteBo[] votations)
    {
        if (votations == null)
        {
            return;
        }

        foreach (var votation in votations)
        {
            Transform(votation);
        }
    }

    private void Transform(VoteBo votation)
    {
        if (votation == null)
        {
            return;
        }

        votation.Libelle = Transform(votation.Libelle);

        Transform(votation.BallotQuestionTitle);
        Transform(votation.BallotQuestion);
    }

    private void Transform(LabelLanguageValueBo[] labels)
    {
        if (labels == null)
        {
            return;
        }

        foreach (var label in labels)
        {
            Transform(label);
        }
    }

    private void Transform(LabelLanguageValueBo label)
    {
        if (label == null)
        {
            return;
        }

        label.Value = Transform(label.Value);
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
            xmlWriter.WriteStartElement("objet");
            xmlWriter.WriteRaw(xml);
            xmlWriter.WriteEndElement();
            xmlWriter.Flush();

            var settings = new XmlReaderSettings();

            if (_schema == null)
            {
                Logger.Debug("[ScrutinXmlEntitiesAndStylingTransformer XmlValid schema is null]");
            }

            if (_schema != null)
            {
                settings.Schemas.Add(_schema);
                settings.ValidationType = ValidationType.Schema;
            }

            memoryStream.Position = 0;

            var xmlReader = XmlReader.Create(memoryStream, settings);
            var xmlDocument = new XmlDocument();

            try
            {
                xmlDocument.Load(xmlReader);
            }
            catch (XmlException e)
            {
                Logger.Error(ErrorEnum.ScrutinXmlEntitiesAndStylingTransformerXmlValidNotWellFormedException,
                    "Exception Message : [{0}], Xml content : [{1}]",
                    e.Message, xml);
            }
            catch (XmlSchemaValidationException e)
            {
                Logger.Error(ErrorEnum.ScrutinXmlEntitiesAndStylingTransformerXmlValidXsdValidationFailed,
                    "Exception Message : [{0}], Xml content : [{1}]",
                    e.Message, xml);
            }
        }
    }
}
