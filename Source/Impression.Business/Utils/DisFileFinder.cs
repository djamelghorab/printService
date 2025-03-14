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

        string pattern = "*configuration*.xml";

        var files = ListFiles(directory, pattern);

        return files;
    }

    public string FindEvotingPrint(string directory)
    {
        Logger.Debug("FindEvotingPrint [{0}]", directory);

        string pattern = "*evoting-print*.xml";

        var files = ListFiles(directory, pattern);

        if (files.Count == 0)
        {
            Logger.Error(Error.DisFileFinderFileNotFound, "[File : Directory {0} has no file with pattern 'evoting-print']", directory);
        }
        else if (files.Count > 1)
        {
            Logger.Error(Error.DisFileFinderIncorrectFilesQuantity, "[File : Directory {0} has too many files with pattern 'evoting-print']", directory);
        }

        return files.FirstOrDefault();
    }

    public virtual List<string> ListFiles(string directory, string pattern)
    {
        Logger.Debug("List [{0}]", directory);

        var files = new List<string>();

        try
        {
            files = Directory.EnumerateFiles(directory, pattern).ToList();
        }
        catch (Exception exception)
        {
            Logger.Error(Error.DisFileFinderDirectoryNotFound, "[Directory : {0} was not found] [Technical message : {1}]", directory, exception.Message);
        }

        return files;
    }
}
