//////////////////////////////////////////////////////////////////////
// VARIABLES
//////////////////////////////////////////////////////////////////////

var target = Argument("target", "Main");
var configuration = Argument("configuration", "Release");
var version = "2.22.0";
var debug = false;

var tempDir = @".\Temp";
var solutionDir = @"..\Source\";
var solutionFile = @$"{solutionDir}Impression.sln";
var impressionUiProject = @$"{solutionDir}Impression.UI\Impression.UI.csproj";
var publishProfileFile = @$"{solutionDir}Impression.UI\Properties\PublishProfiles\ReleaseCakePoste.pubxml";
var packageName = $"vcps-{version}";

var vcpsExeFileName = "VotingCardPrintService";
var vcpsConfigFile = @$"{solutionDir}Impression.Config\App.UI.Poste.Prod.config";
var vcpsLogConfigFile = @$"{solutionDir}Impression.Config\Log4net.Prod.config";
var businessXmlDir = @$"{solutionDir}Impression.Business\Xml";
var thirdpartyDir = @"..\3rdparty";
var fontDir = @"..\Font";
var imageDir = @"..\Image";

//////////////////////////////////////////////////////////////////////
// UTILS
//////////////////////////////////////////////////////////////////////

public static class Helper
{
    public static void WriteTextToFile(string sFilePath, string text)
    {
        var filePath = new FilePath(sFilePath);
        var fileSystem = new FileSystem();

        using (var fileStream = fileSystem.GetFile(filePath).Open(FileMode.Create))
        {
            using (var streamWriter = new StreamWriter(fileStream, leaveOpen: false))
            {
                streamWriter.WriteLine(text);
            }
        }
    }
}

//////////////////////////////////////////////////////////////////////
// TASKS
//////////////////////////////////////////////////////////////////////

Task("Clean")
    .Does(() =>
{
    var projects = new string[]
    {
        "Impression",
        "Impression.App",
        "Impression.Bo",
        "Impression.Business",
        "Impression.Config",
        "Impression.Encryption",
        "Impression.Engine",
        "Impression.Generated",
        "Impression.Tests",
        "Impression.UI",
    };

    foreach (var project in projects)
    {
        DeleteDirectory(@$"{solutionDir}\{project}\bin", new DeleteDirectorySettings { Recursive = true });
        DeleteDirectory(@$"{solutionDir}\{project}\obj", new DeleteDirectorySettings { Recursive = true });
    }
});

Task("Restore")
    .Does(() =>
{
    DotNetRestore(solutionDir);
});

Task("Build")
    .Does(() =>
{
    DotNetBuild(solutionFile, new DotNetBuildSettings
    {
        Configuration = configuration,
    });
});

Task("Test")
    .Does(() =>
{
    DotNetTest(solutionFile, new DotNetTestSettings
    {
        Configuration = configuration,
        NoBuild = true,
    });
});

Task("CleanTempDir")
    .Does(() =>
{
    if (DirectoryExists(tempDir))
    {
        DeleteDirectory(tempDir, new DeleteDirectorySettings
        {
            Recursive = true
        });
    }
});

Task("Publish")
    .Does(() =>
{
    FilePath dotnetPath = new FilePath("dotnet");
    StartProcess(dotnetPath, new ProcessSettings
    {
        Arguments = new ProcessArgumentBuilder()
            .Append("publish")
            .Append(impressionUiProject)
            .Append("-c Release")
            .Append($"/p:PublishProfile={publishProfileFile}")
    });
});

Task("CreatePackage")
    .Does(() =>
{
    MoveFile(@$"{tempDir}\Impression.UI.exe", @$"{tempDir}\{vcpsExeFileName}.exe");
    CopyFile(vcpsConfigFile, @$"{tempDir}\{vcpsExeFileName}.dll.config");
    CopyFile(vcpsLogConfigFile, @$"{tempDir}\Log4net.config");
    DeleteFile(@$"{tempDir}\Impression.UI.dll.config");

    CreateDirectory(@$"{tempDir}\Configuration\Communes");
    CopyFiles(@$"{businessXmlDir}\Communes\Communes*", @$"{tempDir}\Configuration\Communes");

    CreateDirectory(@$"{tempDir}\Configuration\IndexRecord");
    CopyFiles(@$"{businessXmlDir}\IndexRecord\IndexRecord*", @$"{tempDir}\Configuration\IndexRecord");
});

Task("DeployData")
    .Does(() =>
{
    CreateDirectory(@$"{tempDir}\3rdparty\AxCrypt-1.7.3180.0-x64-en-US");
    CopyDirectory(@$"{thirdpartyDir}\AxCrypt-1.7.3180.0-x64-en-US", @$"{tempDir}\3rdparty\AxCrypt-1.7.3180.0-x64-en-US");

    CreateDirectory(@$"{tempDir}\3rdparty\fop-2.9");
    CopyDirectory(@$"{thirdpartyDir}\fop-2.9", @$"{tempDir}\3rdparty\fop-2.9");

    CreateDirectory(@$"{tempDir}\3rdparty\gs10031w64");
    CopyDirectory(@$"{thirdpartyDir}\gs10031w64", @$"{tempDir}\3rdparty\gs10031w64");

    CreateDirectory(@$"{tempDir}\3rdparty\jdk-21.0.3+9-jre");
    CopyDirectory(@$"{thirdpartyDir}\jdk-21.0.3+9-jre", @$"{tempDir}\3rdparty\jdk-21.0.3+9-jre");

    CreateDirectory(@$"{tempDir}\Font");
    CopyDirectory(@$"{fontDir}", @$"{tempDir}\Font");

    CreateDirectory(@$"{tempDir}\Image");
    CopyDirectory(@$"{imageDir}", @$"{tempDir}\Image");
});

Task("HashExe")
    .Does(() =>
{
    var hashAlgorithms = new HashAlgorithm[]
    {
        HashAlgorithm.MD5,
        HashAlgorithm.SHA256,
        HashAlgorithm.SHA512
    };

    foreach (var hashAlgorithm in hashAlgorithms)
    {
        var hash = CalculateFileHash(@$"{tempDir}\{vcpsExeFileName}.exe", hashAlgorithm).ToHex();
        Information($"{vcpsExeFileName}.exe {hashAlgorithm.ToString()} hash: {hash}");
        Helper.WriteTextToFile(@$"{tempDir}\{vcpsExeFileName}.exe.{hashAlgorithm.ToString().ToLower()}", hash);
    }
});

Task("Zip")
    .Does(() =>
{
    var package = @$".\{packageName}.zip";

    if (FileExists(package))
    {
        DeleteFile(package);
    }

    Zip(@$"{tempDir}", package);
});

Task("Main")
    .Does(() =>
{
    if (!debug)
    {
        RunTarget("Restore");
        RunTarget("Build");
        RunTarget("Test");
    }

    RunTarget("Clean");
    RunTarget("CleanTempDir");
    RunTarget("Publish");
    RunTarget("CreatePackage");
    RunTarget("DeployData");
    RunTarget("HashExe");

    if (!debug)
    {
        RunTarget("Zip");
        RunTarget("CleanTempDir");
    }
});

//////////////////////////////////////////////////////////////////////
// EXECUTION
//////////////////////////////////////////////////////////////////////

RunTarget(target);
