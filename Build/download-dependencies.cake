//////////////////////////////////////////////////////////////////////
// VARIABLES
//////////////////////////////////////////////////////////////////////

var target = Argument("target", "Main");
var configuration = Argument("configuration", "Release");
var thirdPartyDir = @"..\3rdparty\";
var downloadDir = @"..\3rdparty\DownloadSources";
var sevenZip = "7z";

// FOP
var fopVersion = "2.10";
var fopUrlBinZipDownload = $"https://archive.apache.org/dist/xmlgraphics/fop/binaries/fop-{fopVersion}-bin.zip";
var fopBinZip = @$"{downloadDir}\fop-{fopVersion}-bin.zip";
var fopBin = @$"{downloadDir}\fop-{fopVersion}-bin";
var fopBinSrc = @$"{downloadDir}\fop-{fopVersion}-bin\fop-{fopVersion}";
var fopBinDeployDir = @$"{thirdPartyDir}\fop-{fopVersion}";
// SHA512 obtained from: https://archive.apache.org/dist/xmlgraphics/fop/binaries/fop-{fopVersion}-bin.zip.sha512
var fopBinZipSha512 = "cb79831948bbc8d637a76cefc3e626b8e3b3b2c0eae48c641f3cf55a777d6fc904021b777ac96787c94d30756483a83f152fb6950f0c4b954dd4654b57027baa";

// GhostScript
var gsVersion = "10051";
var gsUrlExe64Download = $"https://github.com/ArtifexSoftware/ghostpdl-downloads/releases/download/gs{gsVersion}/gs{gsVersion}w64.exe";
var gsExe64 = @$"{downloadDir}\gs{gsVersion}w64.exe";
var gsBin = @$"{downloadDir}\gs{gsVersion}w64";
var gsBinSrc = @$"{downloadDir}\gs{gsVersion}w64";
var gsBinDeployDir = @$"{thirdPartyDir}\gs{gsVersion}w64";
// SHA512 obtained from: https://github.com/ArtifexSoftware/ghostpdl-downloads/releases/download/gs{gsVersion}/SHA512SUMS
var gsExe64Sha512 = "7bbb3eeaf9dc5122d9668de7f52dc88cc70706849df5568d795f886313f7d5ff79b040b36a8d69bca444d90f3b0f1fd3190977528062f38f09630f34f97dcd89";

// Adoptium JRE
var jreMajorVersion = "21";
var jreVersion = "21.0.7";
var jreBuild = "6";
var jreBinZipDownload = $"https://github.com/adoptium/temurin{jreMajorVersion}-binaries/releases/download/jdk-{jreVersion}%2B{jreBuild}/OpenJDK21U-jre_x64_windows_hotspot_{jreVersion}_{jreBuild}.zip";
var jreBinZip = @$"{downloadDir}\OpenJDK{jreMajorVersion}U-jre_x64_windows_hotspot_{jreVersion}_{jreBuild}.zip";
var jreBin = @$"{downloadDir}\OpenJDK{jreMajorVersion}U-jre_x64_windows_hotspot_{jreVersion}_{jreBuild}";
var jreBinSrc = @$"{downloadDir}\OpenJDK{jreMajorVersion}U-jre_x64_windows_hotspot_{jreVersion}_{jreBuild}\jdk-{jreVersion}+{jreBuild}-jre";
var jreBinDeployDir = @$"{thirdPartyDir}\jdk-{jreVersion}+{jreBuild}-jre";
// SHA512 obtained from: https://github.com/adoptium/temurin{jreMajorVersion}-binaries/releases/download/jdk-{jreVersion}%2B{jreBuild}/OpenJDK21U-jre_x64_windows_hotspot_{jreVersion}_{jreBuild}.zip.sha256.txt
var jreZipSha256 = "b2850a96293048ed3020f8bfca2d92a785ae9bf80c7d96bbfe3ec4ccf45aef98";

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

    public int CheckFileHash(string pathFile, string expectedSha, HashAlgorithm hashAlgorithm)
    {
        var fileSystem = new FileSystem();
        var fileHashCalculator = new FileHashCalculator(fileSystem);
        var calculatedSha = fileHashCalculator.Calculate(pathFile, hashAlgorithm).ToHex();
        int result = 0;

        if (expectedSha != calculatedSha)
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
        LoggingAliases.Information(_ctx, $"Expected SHA: [{expectedSha}]");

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

Task("DownloadFOP")
    .Does(() =>
{
    helper.DeleteDirectoryIfExists(fopBin);
    helper.DeleteFileIfExists(fopBinZip);

    DownloadFile(fopUrlBinZipDownload, fopBinZip);
    helper.CheckFileHash(fopBinZip, fopBinZipSha512, HashAlgorithm.SHA512);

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
    helper.CheckFileHash(gsExe64, gsExe64Sha512, HashAlgorithm.SHA512);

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
    helper.CheckFileHash(jreBinZip, jreZipSha256, HashAlgorithm.SHA256);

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
    RunTarget("DownloadFOP");
    RunTarget("DownloadGS");
	RunTarget("DownloadJre");
    RunTarget("FinishDownload");
});

//////////////////////////////////////////////////////////////////////
// EXECUTION
//////////////////////////////////////////////////////////////////////

RunTarget(target);