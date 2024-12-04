//////////////////////////////////////////////////////////////////////
// VARIABLES
//////////////////////////////////////////////////////////////////////

var target = Argument("target", "Main");
var configuration = Argument("configuration", "Release");
var thirdPartyDir = @"..\3rdparty\";
var downloadDir = @"..\3rdparty\DownloadSources";
var sevenZip = "7z";

// AxCrypt
var axcryptBinZipDownload = "https://axcrypt-download.s3.eu-north-1.amazonaws.com/downloads/AxCrypt-1.7.3180.0-Setup.zip";
var axcryptBinZip = @$"{downloadDir}\AxCrypt-1.7.3180.0-Setup.zip";
var axcryptBin = @$"{downloadDir}\AxCrypt-1.7.3180.0-Setup";
var axcryptExeOriginalPath = @$"{downloadDir}\AxCrypt-1.7.3180.0-Setup\AxCrypt-1.7.3180.0-Setup.exe";
var axcryptExeSimplifiedPath = @$"{downloadDir}\AxCrypt-1.7.3180.0-Setup.exe";
var axcryptMsiOriginalPath = @$"{downloadDir}\AxCrypt-1.7.3180.0-Setup\AxCrypt-1.7.3180.0-x64-en-US.msi";
var axcryptMsiSimplifiedPath = @$"{downloadDir}\AxCrypt-1.7.3180.0-x64-en-US.msi";
var axcryptBinSrc = @$"{downloadDir}\AxCrypt-1.7.3180.0-x64-en-US";
var axcryptDeployDir = @$"{thirdPartyDir}\AxCrypt-1.7.3180.0-x64-en-US";
// SHA512 computed with certutil
var axcryptBinZipSha512 = "16defc6ef8daef3373d7cc18b573a0a416144f23be73055639e39c29724422362886a71515151421fd6b3929770045344da8dee81c74a802c4e11641c3d3851f";

// FOP
var fopUrlBinZipDownload = "https://archive.apache.org/dist/xmlgraphics/fop/binaries/fop-2.9-bin.zip";
var fopBinZip = @$"{downloadDir}\fop-2.9-bin.zip";
var fopBin = @$"{downloadDir}\fop-2.9-bin";
var fopBinSrc = @$"{downloadDir}\fop-2.9-bin\fop-2.9";
var fopBinDeployDir = @$"{thirdPartyDir}\fop-2.9";
// SHA512 obtained from: https://archive.apache.org/dist/xmlgraphics/fop/binaries/fop-2.9-bin.zip.sha512
var fopBinZipSha512 = "b467964c42d74eeb1006ff8d6349702a984f9723da62b231813cce7354bdc38e1bf36524f55d08c13588e39fbfe39f04eacb02fd2e2cd65544f7ece7934026ce";

// GhostScript
var gsUrlExe64Download = "https://github.com/ArtifexSoftware/ghostpdl-downloads/releases/download/gs10031/gs10031w64.exe";
var gsExe64 = @$"{downloadDir}\gs10031w64.exe";
var gsBin = @$"{downloadDir}\gs10031w64";
var gsBinSrc = @$"{downloadDir}\gs10031w64";
var gsBinDeployDir = @$"{thirdPartyDir}\gs10031w64";
// SHA512 obtained from: https://github.com/ArtifexSoftware/ghostpdl-downloads/releases/download/gs10031/SHA512SUMS
var gsExe64Sha512 = "3280e834d17b5a331d7a389ce3de5df046c125907885b358dd44805b2067c554f05990232183c19a1620b5093ec2df29b97d446ee074867dfb7f3aee4d121662";

// Adoptium JRE
var jreBinZipDownload = "https://github.com/adoptium/temurin21-binaries/releases/download/jdk-21.0.3%2B9/OpenJDK21U-jre_x64_windows_hotspot_21.0.3_9.zip";
var jreBinZip = @$"{downloadDir}\OpenJDK21U-jre_x64_windows_hotspot_21.0.3_9.zip";
var jreBin = @$"{downloadDir}\OpenJDK21U-jre_x64_windows_hotspot_21.0.3_9";
var jreBinSrc = @$"{downloadDir}\OpenJDK21U-jre_x64_windows_hotspot_21.0.3_9\jdk-21.0.3+9-jre";
var jreBinDeployDir = @$"{thirdPartyDir}\jdk-21.0.3+9-jre";
// SHA512 computed with certutil
var jreZipSha512 = "e35ed06ad58bde2a0f76177031a36bad99174a5f2af9befa759a1f2890b6bc7c993e5134f808a89301b2f4fc32949eac50fee08bc77c9e685f4e9cfa909ca302";

//////////////////////////////////////////////////////////////////////
// UTILS
//////////////////////////////////////////////////////////////////////

public class Helper
{
    private ICakeContext _ctx;

    public Helper(ICakeContext ctx)
    {
        _ctx = ctx;
    }

    public int CheckFileHash(string pathFile, string expectedSha512)
    {
        var fileSystem = new FileSystem();
        var fileHashCalculator = new FileHashCalculator(fileSystem);
        var sha512Calculated = fileHashCalculator.Calculate(pathFile, HashAlgorithm.SHA512).ToHex();
        int result = 0;

        if (expectedSha512 != sha512Calculated)
        {
            LoggingAliases.Error(_ctx, $"The hash of the file doesn't match expected value.");
            result = 0;
        }
        else
        {
            LoggingAliases.Information(_ctx, $"The hash of the file matches the expected value.");
            result = 1;
        }

        LoggingAliases.Information(_ctx, $"File: [{pathFile}]");
        LoggingAliases.Information(_ctx, $"Expected SHA512: [{expectedSha512}]");

        return result;
    }

    public void DeleteDirectoryIfExists(string dir)
    {
        if (DirectoryAliases.DirectoryExists(_ctx, dir))
        {
            DirectoryAliases.DeleteDirectory(_ctx, dir, new DeleteDirectorySettings
            {
                Recursive = true
            });
        }
    }

    public void DeleteDirectoryIfExistsAndCreate(string dir)
    {
        DeleteDirectoryIfExists(dir);
        DirectoryAliases.CreateDirectory(_ctx, dir);
    }

    public void DeleteFileIfExists(string file)
    {
        if (FileAliases.FileExists(_ctx, file))
        {
            FileAliases.DeleteFile(_ctx, file);
        }
    }
}

Helper helper;

//////////////////////////////////////////////////////////////////////
// TASKS
//////////////////////////////////////////////////////////////////////

Task("PrepareDownload")
    .Does((ctx) =>
{
    helper = new Helper(ctx);
    helper.DeleteDirectoryIfExistsAndCreate(downloadDir);
});

Task("DownloadAxcrypt")
    .Does(() =>
{
    helper.DeleteDirectoryIfExists(axcryptBin);
    helper.DeleteFileIfExists(axcryptBinZip);

    DownloadFile(axcryptBinZipDownload, axcryptBinZip);
    helper.CheckFileHash(axcryptBinZip, axcryptBinZipSha512);

    helper.DeleteDirectoryIfExists(axcryptBin);
    Unzip(axcryptBinZip, axcryptBin);
    helper.DeleteFileIfExists(axcryptExeSimplifiedPath);

    MoveFile(
        axcryptExeOriginalPath,
        axcryptExeSimplifiedPath
    );

    helper.DeleteDirectoryIfExists(axcryptBin);

    StartProcess(sevenZip, new ProcessSettings
    {
        RedirectStandardOutput = true,
        RedirectStandardError = false,
        Arguments = new ProcessArgumentBuilder()
            .Append("e")
            .Append(axcryptExeSimplifiedPath)
            .Append("-o" + axcryptBin)
    });

    helper.DeleteFileIfExists(axcryptMsiSimplifiedPath);

    MoveFile(
        axcryptMsiOriginalPath,
        axcryptMsiSimplifiedPath
    );

    helper.DeleteDirectoryIfExists(axcryptBin);
    helper.DeleteDirectoryIfExists(axcryptBinSrc);

    StartProcess(sevenZip, new ProcessSettings
    {
        RedirectStandardOutput = true,
        RedirectStandardError = false,
        Arguments = new ProcessArgumentBuilder()
            .Append("e")
            .Append(axcryptMsiSimplifiedPath)
            .Append("-o" + axcryptBinSrc)
    });

    helper.DeleteDirectoryIfExistsAndCreate(axcryptDeployDir);
    CopyDirectory(axcryptBinSrc, axcryptDeployDir);
});

Task("DownloadFOP")
    .Does(() =>
{
    helper.DeleteDirectoryIfExists(fopBin);
    helper.DeleteFileIfExists(fopBinZip);

    DownloadFile(fopUrlBinZipDownload, fopBinZip);
    helper.CheckFileHash(fopBinZip, fopBinZipSha512);

    Unzip(fopBinZip, fopBin);

    helper.DeleteDirectoryIfExistsAndCreate(fopBinDeployDir);
    CopyDirectory(fopBinSrc, fopBinDeployDir);
});

Task("DownloadGS")
    .Does(() =>
{
    helper.DeleteDirectoryIfExists(gsBin);
    helper.DeleteFileIfExists(gsExe64);

    DownloadFile(gsUrlExe64Download, gsExe64);
    helper.CheckFileHash(gsExe64, gsExe64Sha512);

    StartProcess(sevenZip, new ProcessSettings
    {
        RedirectStandardOutput = true,
        RedirectStandardError = false,
        Arguments = new ProcessArgumentBuilder()
            .Append("x")
            .Append(gsExe64)
            .Append("-o" + gsBin)
            .Append(@"bin\**")
    });

    helper.DeleteDirectoryIfExistsAndCreate(gsBinDeployDir);
    CopyDirectory(gsBinSrc, gsBinDeployDir);
});

Task("DownloadJre")
    .Does(() =>
{
    helper.DeleteDirectoryIfExists(jreBin);
    helper.DeleteFileIfExists(jreBinZip);

    DownloadFile(jreBinZipDownload, jreBinZip);
    helper.CheckFileHash(jreBinZip, jreZipSha512);

    Unzip(jreBinZip, jreBin);

    helper.DeleteDirectoryIfExistsAndCreate(jreBinDeployDir);
    CopyDirectory(jreBinSrc, jreBinDeployDir);
});

Task("FinishDownload")
    .Does(() =>
{
    helper.DeleteDirectoryIfExists(downloadDir);
});

Task("Main")
    .Does(() =>
{
    RunTarget("PrepareDownload");
    RunTarget("DownloadAxcrypt");
    RunTarget("DownloadFOP");
    RunTarget("DownloadGS");
	RunTarget("DownloadJre");
    RunTarget("FinishDownload");
});

//////////////////////////////////////////////////////////////////////
// EXECUTION
//////////////////////////////////////////////////////////////////////

RunTarget(target);