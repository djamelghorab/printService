//////////////////////////////////////////////////////////////////////
// VARIABLES
//////////////////////////////////////////////////////////////////////

var target = Argument("target", "Main");
var canton = Argument("canton", ""); // Possible values : SwissPost, BS, GR, TG
var configuration = "Release";
var version = "3.0.0";
var debug = false;

var solutionDir = @"..\Source\";
var solutionFile = @$"{solutionDir}Impression.sln";
var impressionUiProject = @$"{solutionDir}Impression.UI\Impression.UI.csproj";
var publishProfileFile = @$"{solutionDir}Impression.UI\Properties\PublishProfiles\Release{canton}.pubxml";
var packageName = $"vcps-{version}-{canton.ToLower()}";
var tempDir = @$".\vcps-{canton.ToLower()}-temp";
var vcpsExeFileName = "VotingCardPrintService";

var fopDirectory = "fop-2.10";
var gsDirectory = "gs10040w64";
var jreDirectory = "jdk-21.0.5+11-jre";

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

Task("ValidateArguments")
    .Does(() =>
{
    var validCantons = new string[] { "SwissPost", "BS", "GR", "TG" };

    if (!validCantons.Contains(canton))
    {
        throw new Exception(
            String.Format("Invalid argument 'canton'. Provided value: {0}. Possible values (case sensitive): [{1}]",
                canton,
                String.Join(", ", validCantons)));
    }
});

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
        "Impression.Engine",
        "Impression.Generated",
        "Impression.Tests",
        "Impression.UI",
    };

    foreach (var project in projects)
    {
        DeleteDirectory(@$"{solutionDir}\{project}\bin", new DeleteDirectorySettings { Recursive = true, Force = true });
        DeleteDirectory(@$"{solutionDir}\{project}\obj", new DeleteDirectorySettings { Recursive = true, Force = true });
    }
});

Task("Restore")
    .Does(() =>
{
    DotNetRestore(solutionDir);
});

Task("SonarBegin")
    .Does(() =>
{
    FilePath dotnetPath = new FilePath("dotnet");
    StartProcess(dotnetPath, new ProcessSettings
    {
        Arguments = new ProcessArgumentBuilder()
            .Append("sonarscanner")
            .Append("begin")
            .Append("/k:\"voting-card-print-service\"")
            .Append("/d:sonar.token=\"sqp_855fa11ae83779a54037cb89af83dc88b6637ad5\"")
            .Append("/d:sonar.host.url=\"https://sonar.tools.pnet.ch\"")
            .Append("/d:sonar.exclusions=\"**/*.java,**/jenkins/**,**/Image/**,**/Font/**,**/Doc/**,**/Dataset/**,**/3rdparty/**,**/.idea/**\"")
            .Append("/d:sonar.branch.name=\"develop\"")
    });
});

Task("SonarBuild")
    .Does(() =>
{
    DotNetBuild(solutionFile, new DotNetBuildSettings
    {
        Configuration = configuration,
        NoIncremental = true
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

Task("SonarEnd")
    .Does(() =>
{
    FilePath dotnetPath = new FilePath("dotnet");
    StartProcess(dotnetPath, new ProcessSettings
    {
        Arguments = new ProcessArgumentBuilder()
            .Append("sonarscanner")
            .Append("end")
            .Append("/d:sonar.token=\"sqp_855fa11ae83779a54037cb89af83dc88b6637ad5\"")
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
    // Configurations
    var configDir = @$"{solutionDir}Impression.Config";
    MoveFile(@$"{tempDir}\Impression.UI.exe", @$"{tempDir}\{vcpsExeFileName}.exe");
    CopyFile(@$"{configDir}\App.Release.{canton}.config", @$"{tempDir}\{vcpsExeFileName}.config");
    CopyFile(@$"{configDir}\App.Release.Doc.config", @$"{tempDir}\{vcpsExeFileName}.Doc.config");

    CreateDirectory(@$"{tempDir}\Configuration");
    CopyFile(@$"{configDir}\Log4net.Release.config", @$"{tempDir}\Configuration\Log4net.config");
    MoveFile(@$"{tempDir}\fop.xconf", @$"{tempDir}\Configuration\fop.xconf");

    DeleteFile(@$"{tempDir}\Log4net.config");

    // Fonts
    CreateDirectory(@$"{tempDir}\Fonts");
    CopyDirectory(@$"..\Font", @$"{tempDir}\Fonts");

    // Images
    CreateDirectory(@$"{tempDir}\Images");
    CopyDirectory(@$"..\Image\{canton}", @$"{tempDir}\Images\{canton}");
    CopyDirectory(@$"..\Image\Shared", @$"{tempDir}\Images\Shared");

    // Municipalities
    var businessXmlDir = @$"{solutionDir}Impression.Business\Xml";
    CreateDirectory(@$"{tempDir}\Municipalities");
    CopyFile(@$"{businessXmlDir}\Municipalities\Municipalities.xsd", @$"{tempDir}\Municipalities\Municipalities.xsd");
    CopyFile(@$"{businessXmlDir}\Municipalities\Municipalities{canton}.xml", @$"{tempDir}\Municipalities\Municipalities{canton}.xml");

    // Index record
    if (FileExists(@$"{businessXmlDir}\IndexRecord\IndexRecord{canton}.xml"))
    {
        CreateDirectory(@$"{tempDir}\IndexRecord");
        CopyFile(@$"{businessXmlDir}\IndexRecord\IndexRecord.xsd", @$"{tempDir}\IndexRecord\IndexRecord.xsd");
        CopyFile(@$"{businessXmlDir}\IndexRecord\IndexRecord{canton}.xml", @$"{tempDir}\IndexRecord\IndexRecord{canton}.xml");
    }

    // Layouts
    var layoutDir = @$"{solutionDir}Impression.Business\XslLayout";
    CreateDirectory(@$"{tempDir}\Layout");
    CopyFile(@$"{layoutDir}\{canton}VotingCard.xsl", @$"{tempDir}\Layout\{canton}VotingCard.xsl");
    CopyFile(@$"{layoutDir}\{canton}VotingCardFo.xsl", @$"{tempDir}\Layout\{canton}VotingCardFo.xsl");
    CopyFile(@$"{layoutDir}\DeliveryNote.xsl", @$"{tempDir}\Layout\DeliveryNote.xsl");
    CopyFile(@$"{layoutDir}\DeliveryNoteFo.xsl", @$"{tempDir}\Layout\DeliveryNoteFo.xsl");
    CopyFile(@$"{layoutDir}\PrintedCardList.xsl", @$"{tempDir}\Layout\PrintedCardList.xsl");
    CopyFile(@$"{layoutDir}\PrintedCardListFo.xsl", @$"{tempDir}\Layout\PrintedCardListFo.xsl");
});

Task("IncludeDependencies")
    .Does(() =>
{
    var thirdPartyDir = @"..\3rdparty";

    CreateDirectory(@$"{tempDir}\3rdparty\{fopDirectory}");
    CopyDirectory(@$"{thirdPartyDir}\{fopDirectory}", @$"{tempDir}\3rdparty\{fopDirectory}");

    CreateDirectory(@$"{tempDir}\3rdparty\{gsDirectory}");
    CopyDirectory(@$"{thirdPartyDir}\{gsDirectory}", @$"{tempDir}\3rdparty\{gsDirectory}");

    CreateDirectory(@$"{tempDir}\3rdparty\{jreDirectory}");
    CopyDirectory(@$"{thirdPartyDir}\{jreDirectory}", @$"{tempDir}\3rdparty\{jreDirectory}");
});

Task("ComputeHashes")
    .Does(() =>
{
    var hashAlgorithms = new HashAlgorithm[]
    {
        HashAlgorithm.MD5,
        HashAlgorithm.SHA256,
        HashAlgorithm.SHA512
    };

    CreateDirectory(@$"{tempDir}\Hashes");

    foreach (var hashAlgorithm in hashAlgorithms)
    {
        var hash = CalculateFileHash(@$"{tempDir}\{vcpsExeFileName}.exe", hashAlgorithm).ToHex();
        Information($"{vcpsExeFileName}.exe {hashAlgorithm.ToString()} hash: {hash}");
        Helper.WriteTextToFile(@$"{tempDir}\Hashes\{vcpsExeFileName}.exe.{hashAlgorithm.ToString().ToLower()}", hash);
    }
});

Task("ZipPackage")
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
    RunTarget("ValidateArguments");

    if (!debug)
    {
        RunTarget("Restore");
        RunTarget("SonarBegin");
        RunTarget("SonarBuild");
        RunTarget("Test");
        RunTarget("SonarEnd");
    }

    RunTarget("Clean");
    RunTarget("CleanTempDir");
    RunTarget("Publish");
    RunTarget("CreatePackage");
    RunTarget("IncludeDependencies");
    RunTarget("ComputeHashes");

    if (!debug)
    {
        RunTarget("ZipPackage");
        RunTarget("CleanTempDir");
    }
});

//////////////////////////////////////////////////////////////////////
// EXECUTION
//////////////////////////////////////////////////////////////////////

RunTarget(target);
