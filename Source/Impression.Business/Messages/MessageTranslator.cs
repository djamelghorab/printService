using Impression.Enums;
using Impression.Generated.ErrorMessageXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Serialization;

namespace Impression.Business.Messages;

public class MessageTranslator
{
    public const string DefaultWarning = "DefaultWarning";
    public const string DefaultError = "DefaultError";

    private readonly CantonEnum _canton;
    private readonly Dictionary<LangueEnum, ErrorMessages> _errorDictionary;

    public MessageTranslator(CantonEnum canton)
    {
        _canton = canton;
        _errorDictionary = PopulateErrorDictionary();
    }

    public string TranslateMessage(WarningEnum warningEnum)
    {
        return TranslateMessage(warningEnum, DefaultWarning);
    }

    public string TranslateDescription(WarningEnum warningEnum)
    {
        return TranslateDescription(warningEnum, DefaultWarning);
    }

    public string TranslateMessage(ErrorEnum errorEnum)
    {
        return TranslateMessage(errorEnum, DefaultError);
    }

    public string TranslateDescription(ErrorEnum errorEnum)
    {
        return TranslateDescription(errorEnum, DefaultError);
    }

    internal string TranslateMessage(Enum enumValue, string defaultId)
    {
        var currentDictionary = _errorDictionary[GetCurrentLanguage()];
        var errorMessage = currentDictionary.ErrorMessage.FirstOrDefault(x => x.Id.ToString() == enumValue.ToString());
        return errorMessage != null ? errorMessage.Message : currentDictionary.ErrorMessage.FirstOrDefault(x => x.Id.ToString() == defaultId).Message;
    }

    internal string TranslateDescription(Enum enumValue, string defaultId)
    {
        var currentDictionary = _errorDictionary[GetCurrentLanguage()];
        var errorMessage = currentDictionary.ErrorMessage.FirstOrDefault(x => x.Id.ToString() == enumValue.ToString());
        return errorMessage != null ? errorMessage.Description : currentDictionary.ErrorMessage.FirstOrDefault(x => x.Id.ToString() == defaultId).Description;
    }

    internal Dictionary<LangueEnum, ErrorMessages> PopulateErrorDictionary()
    {
        var errorDictionary = new Dictionary<LangueEnum, ErrorMessages>
        {
            [LangueEnum.Francais] = LoadErrorsForLanguage(LangueEnum.Francais),
            [LangueEnum.Allemand] = LoadErrorsForLanguage(LangueEnum.Allemand)
        };

        foreach (var errors in errorDictionary.Values)
        {
            foreach (var error in errors.ErrorMessage)
            {
                error.Description = ReplacePlaceholders(error.Description);
                error.Message = ReplacePlaceholders(error.Message);
            }
        }

        return errorDictionary;
    }

    internal ErrorMessages LoadErrorsForLanguage(LangueEnum langue)
    {
        string errorManifestResourceString;
        switch (langue)
        {
            case LangueEnum.Francais:
                errorManifestResourceString = "Impression.Business.Messages.ErrorMessage_fr.xml";
                break;
            case LangueEnum.Allemand:
                errorManifestResourceString = "Impression.Business.Messages.ErrorMessage_de.xml";
                break;
            default:
                errorManifestResourceString = "Impression.Business.Messages.ErrorMessage_fr.xml";
                break;
        }

        using var xmlErrorMessage = Assembly.GetExecutingAssembly().GetManifestResourceStream(errorManifestResourceString);
        using var file = new StreamReader(xmlErrorMessage);
        var reader = new XmlSerializer(typeof(ErrorMessages));
        return (ErrorMessages)reader.Deserialize(file);
    }

    internal string ReplacePlaceholders(string sourceString)
    {
        sourceString = sourceString.Replace("%EVOTING_FOLDER%", "evoting-print");
        sourceString = sourceString.Replace("%EVOTING_FILE%", "evoting-print.xml");
        sourceString = sourceString.Replace("%ELECTOR_FILE%", "configuration.xml");
        sourceString = sourceString.Replace("%CANDIDATE_FILE%", "configuration.xml");
        sourceString = sourceString.Replace("%CANTON%", _canton.ToString());
        return sourceString;
    }

    internal LangueEnum GetCurrentLanguage()
    {
        var cultureInfo = CultureInfo.CurrentUICulture;
        switch (cultureInfo.TwoLetterISOLanguageName)
        {
            case "fr":
                return LangueEnum.Francais;
            case "de":
                return LangueEnum.Allemand;
            default:
                return LangueEnum.Francais;
        }
    }
}
