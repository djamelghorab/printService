// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Enums;
using Impression.Generated.ErrorMessageXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Xml.Serialization;

namespace Impression.Business.Messages;

public class MessageTranslator
{
    public const string DefaultWarning = "DefaultWarning";
    public const string DefaultError = "DefaultError";

    private readonly Canton _canton;
    private readonly Dictionary<VoterLanguage, ErrorMessages> _errorDictionary;

    public MessageTranslator(Canton canton)
    {
        _canton = canton;
        _errorDictionary = PopulateErrorDictionary();
    }

    public string TranslateMessage(Warning warningEnum)
    {
        return TranslateMessage(warningEnum, DefaultWarning);
    }

    public string TranslateMessage(Error errorEnum)
    {
        return TranslateMessage(errorEnum, DefaultError);
    }

    internal string TranslateMessage(Enum enumValue, string defaultId)
    {
        var errorMessage = FindErrorMessage(enumValue, defaultId);
        return errorMessage.Message;
    }

    public string TranslateDescription(Warning warningEnum)
    {
        return TranslateDescription(warningEnum, DefaultWarning);
    }

    public string TranslateDescription(Error errorEnum)
    {
        return TranslateDescription(errorEnum, DefaultError);
    }

    internal string TranslateDescription(Enum enumValue, string defaultId)
    {
        var errorMessage = FindErrorMessage(enumValue, defaultId);
        return errorMessage.Description;
    }

    private ErrorMessage FindErrorMessage(Enum enumValue, string defaultId)
    {
        var errorMessages = _errorDictionary[GetCurrentLanguage()]?.ErrorMessage;

        var errorMessage = Array.Find(
            errorMessages,
            x => x.Id.ToString() == enumValue.ToString());

        errorMessage ??= Array.Find(
                errorMessages,
                x => x.Id.ToString() == defaultId);

        return errorMessage;
    }

    internal Dictionary<VoterLanguage, ErrorMessages> PopulateErrorDictionary()
    {
        var errorDictionary = new Dictionary<VoterLanguage, ErrorMessages>
        {
            [VoterLanguage.French] = LoadErrorsForLanguage(VoterLanguage.French),
            [VoterLanguage.German] = LoadErrorsForLanguage(VoterLanguage.German)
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

    internal ErrorMessages LoadErrorsForLanguage(VoterLanguage language)
    {
        string errorManifestResourceString = language switch
        {
            VoterLanguage.French => "Impression.Business.Messages.ErrorMessage_fr.xml",
            VoterLanguage.German => "Impression.Business.Messages.ErrorMessage_de.xml",
            _ => "Impression.Business.Messages.ErrorMessage_fr.xml",
        };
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

    internal VoterLanguage GetCurrentLanguage()
    {
        var cultureInfo = CultureInfo.CurrentUICulture;
        return cultureInfo.TwoLetterISOLanguageName switch
        {
            "fr" => VoterLanguage.French,
            "de" => VoterLanguage.German,
            _ => VoterLanguage.French,
        };
    }
}
