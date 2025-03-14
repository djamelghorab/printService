// (c) Copyright 2025 Swiss Post Ltd.

using System;
using System.Diagnostics;
using System.IO;

namespace Impression.Extensions
{
    public static class UriExtensions
    {
        private static Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(UriExtensions));

        public static void OpenInWindowsExplorer(this Uri uri)
        {
            if (!File.Exists(uri.OriginalString) && !Directory.Exists(uri.OriginalString))
            {
                Logger.Error(Enums.Error.UriExtensions_OpenFileExplorer, "Directory or file [{0}] not found.", uri.ToString());
                return;
            }

            string explorerPath = Environment.GetEnvironmentVariable("WINDIR") + "\\explorer.exe";

            if (!File.Exists(explorerPath))
            {
                Logger.Error(Enums.Error.UriExtensions_OpenFileExplorer, "explorer.exe path could not be determined");
                return;
            }

            Process.Start(explorerPath, uri.OriginalString);
        }
    }
}
