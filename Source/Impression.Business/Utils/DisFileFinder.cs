// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Impression.Business.Utils;

public class DisFileFinder
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(DisFileFinder));

    public List<string> FindEvotingConfig(string directory)
    {
        Logger.Debug("ListConfiguration [{0}]", directory);

        string pattern = "configuration*.xml";

        var files = ListFiles(directory, pattern);

        return files;
    }

    public string FindEvotingPrint(string directory)
    {
        Logger.Debug("FindEvotingPrint [{0}]", directory);

        string pattern = "evoting-print_*.xml";

        var files = ListFiles(directory, pattern);

        if (files.Count == 0)
        {
            Logger.Error(Error.DisFileFinderFileNotFound, "[File : Directory {0} has no file starting with pattern 'evoting-print_']", directory);
        }
        else if (files.Count > 1)
        {
            Logger.Error(Error.DisFileFinderIncorrectFilesQuantity, "[File : Directory {0} has too many files starting with pattern 'evoting-print_']", directory);
        }

        return files.FirstOrDefault();
    }

    public List<string> ListFiles(string directory, string pattern)
    {
        Logger.Debug("List [{0}]", directory);

        var files = new List<string>();

        try
        {
            files = EnumerateFiles(directory, pattern);
        }
        catch (Exception exception)
        {
            Logger.Error(Error.DisFileFinderDirectoryNotFound, "[Directory : {0} was not found] [Technical message : {1}]", directory, exception.Message);
        }

        return SanitizeFileNames(files);
    }

    public virtual List<string> EnumerateFiles(string directory, string pattern)
    {
        return Directory.EnumerateFiles(directory, pattern).ToList();
    }

    private List<string> SanitizeFileNames(List<string> files)
    {
        var sanitizedFiles = new List<string>();

        foreach (string file in files)
        {
            string fileName = Path.GetFileNameWithoutExtension(file);
            bool isValid = true;
            foreach (char c in fileName)
            {
                if (!IsSafeCharacter(c))
                {
                    isValid = false;
                    break;
                }
            }

            if (isValid)
            {
                sanitizedFiles.Add(file);
            }
            else
            {
                Logger.Error(Error.DisFileFinderIncorrectFileName, "[File : {0} has characters not accepted by sanitization]", file);
            }
        }
        return sanitizedFiles;
    }

    private static bool IsSafeCharacter(char c)
    {
        return
            (c >= 'a' && c <= 'z') ||
            (c >= 'A' && c <= 'Z') ||
            (c >= '0' && c <= '9') ||
            c == '.' || c == '-' || c == '_';
    }
}
