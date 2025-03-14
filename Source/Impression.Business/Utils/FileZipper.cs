// (c) Copyright 2025 Swiss Post Ltd.

using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

namespace Impression.Business.Utils;

public class FileZipper
{
    public void Add(string zipFile, List<string> filesPath)
    {
        var zipInfo = new FileInfo(zipFile);

        var zipArchiveMode = zipInfo.Exists ? ZipArchiveMode.Update : ZipArchiveMode.Create;
        using var zipArchive = ZipFile.Open(zipFile, zipArchiveMode);
        foreach (string filePath in filesPath)
        {
            var fileInfo = new FileInfo(filePath);
            zipArchive.CreateEntryFromFile(filePath, fileInfo.Name, CompressionLevel.Optimal);
        }
    }
}
