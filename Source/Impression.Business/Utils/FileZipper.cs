using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

namespace Impression.Business.Utils;

public class FileZipper
{
    public void Add(string zipfile, List<string> filesPath)
    {
        var zipinfo = new FileInfo(zipfile);

        var mode = zipinfo.Exists ? ZipArchiveMode.Update : ZipArchiveMode.Create;
        using var archive = ZipFile.Open(zipfile, mode);
        foreach (string filePath in filesPath)
        {
            var fileInfo = new FileInfo(filePath);
            archive.CreateEntryFromFile(filePath, fileInfo.Name, CompressionLevel.Optimal);
        }
    }
}
