//////////////////////////////////////////////////////////////////////
// VARIABLES
//////////////////////////////////////////////////////////////////////

var target = Argument("target", "Main");
var canton = Argument("canton", "");
var debug = false;
var configuration = "Release";
var version = "3.3.1.1";

var solutionDir = debug ? @"..\solution\" : @"..\Source\";
var solutionFile = @$"{solutionDir}Impression.sln";
var impressionUiProject = @$"{solutionDir}Impression.UI\Impression.UI.csproj";
var publishProfileFile = @$"{solutionDir}Impression.UI\Properties\PublishProfiles\Release.pubxml";
var packageName = $"vcps-{version}-{canton.ToLower()}";
var tempDir = @$".\vcps-temp";
var outDir = @$".\Output";
var vcpsExeFileName = "VotingCardPrintService";
var sampleEncryptionPassword = "VeryVeryLongPassword1234567==$$";

var thirdPartyDir = @"..\3rdparty";
var thirdParties = new string[]
{
    "fop-2.11",
    "gs10051w64",
    "jdk-21.0.8+9-jre"
};

//////////////////////////////////////////////////////////////////////
// UTILS
//////////////////////////////////////////////////////////////////////

static void WriteTextToFile(string sFilePath, string text)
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

//////////////////////////////////////////////////////////////////////
// TASKS
//////////////////////////////////////////////////////////////////////

Task("CheckEnvironment")
    .Does(() =>
{
    // Check that .NET SDK version is correct
    var globalJsonPath = @".\global.json";
    if (!FileExists(globalJsonPath))
    {
        throw new Exception("Missing global.json.");
    }

    var content = System.IO.File.ReadAllText(globalJsonPath);
    var match = System.Text.RegularExpressions.Regex.Match(content, "\"version\"\\s*:\\s*\"([^\"]+)\"");

    if (!match.Success)
    {
        throw new Exception("Could not extract .NET SDK version from global.json.");
    }

    var expectedVersion = match.Groups[1].Value;

    string actualVersion = null;
    StartProcess("dotnet", new ProcessSettings
    {
        Arguments = "--version",
        RedirectStandardOutput = true,
        RedirectedStandardOutputHandler = line =>
        {
            if (string.IsNullOrWhiteSpace(actualVersion) && !string.IsNullOrWhiteSpace(line))
            {
                actualVersion = line.Trim();
            }

            return line;
        }
    });

    Information("Expected .NET SDK version: {0}", expectedVersion);
    Information("Actual .NET SDK version: {0}", actualVersion);

    if (!actualVersion.Equals(expectedVersion))
    {
        throw new Exception($"Incorrect .NET SDK in use: {actualVersion}. Expected: {expectedVersion}. Please install the correct version of the .NET SDK from https://dotnet.microsoft.com/en-us/download/dotnet.");
    }
});

Task("CheckThirdParties")
    .Does(() => {
    // Check that 3rd party have been downloaded
    foreach (var thirdParty in thirdParties)
    {
        if (!DirectoryExists(@$"{thirdPartyDir}\{thirdParty}"))
        {
            throw new Exception($"Missing third-party dependency: {thirdParty}. Please download all third-party dependencies using the '.\\download-dependencies.bat' script.");
        }
    }
});

Task("ValidateArguments")
    .Does(() =>
{
    var validCantons = new string[] { "BS", "GR", "LU", "TG", "SwissPost" };

    if (!validCantons.Contains(canton))
    {
        throw new Exception(
            String.Format("Invalid argument 'canton'. Provided value: {0}. Possible values (case sensitive): [{1}]",
                canton,
                String.Join(", ", validCantons)));
    }
});

Task("CreatePackage")
    .Does(() =>
{
    var businessXmlDir = @$"{solutionDir}Impression.Business\Xml";

    // Configurations
    var configDir = @$"{solutionDir}Impression.Config";
    CreateDirectory(@$"{tempDir}\{canton}");

    CopyFile(@$"{configDir}\App.Release.{canton}.config", @$"{tempDir}\{canton}\{vcpsExeFileName}.config");

    CreateDirectory(@$"{tempDir}\{canton}\Configuration");
	if(FileExists(@$"{tempDir}\Log4net.config"))
    {
        DeleteFile(@$"{tempDir}\Log4net.config");
    }    
    CopyFile(@$"{configDir}\Log4net.Release.config", @$"{tempDir}\{canton}\Configuration\Log4net.config");
    CopyFile(@$"{tempDir}\fop.xconf", @$"{tempDir}\{canton}\Configuration\fop.xconf");

	var matchingConfigFiles = GetFiles(@$"{businessXmlDir}\CantonConfiguration\Configuration{canton}*.xml");
	foreach (var f in matchingConfigFiles)
	{
		Console.WriteLine(@$"Config: {f.GetFilename()}");
		CopyFile(@$"{businessXmlDir}\CantonConfiguration\{f.GetFilename()}", @$"{tempDir}\{canton}\Configuration\{f.GetFilename()}");
	}

    System.IO.File.WriteAllText(@$"{tempDir}\{canton}\Configuration\encryption_password.txt", sampleEncryptionPassword);

    // Fonts
    CreateDirectory(@$"{tempDir}\{canton}\Fonts");
    CopyDirectory(@$"..\Font", @$"{tempDir}\{canton}\Fonts");

    // Images
    CreateDirectory(@$"{tempDir}\{canton}\Images");
    CopyDirectory(@$"..\Image\{canton}", @$"{tempDir}\{canton}\Images\{canton}");
    CopyDirectory(@$"..\Image\Shared", @$"{tempDir}\{canton}\Images\Shared");

    // Index record
    if (FileExists(@$"{businessXmlDir}\IndexRecord\IndexRecord{canton}.xml"))
    {
        CreateDirectory(@$"{tempDir}\{canton}\IndexRecord");
        CopyFile(@$"{businessXmlDir}\IndexRecord\IndexRecord.xsd", @$"{tempDir}\{canton}\IndexRecord\IndexRecord.xsd");
        CopyFile(@$"{businessXmlDir}\IndexRecord\IndexRecord{canton}.xml", @$"{tempDir}\{canton}\IndexRecord\IndexRecord{canton}.xml");
    }

    // Layout
    CreateDirectory(@$"{tempDir}\{canton}\Layout");
    CopyDirectory(@$"{solutionDir}Impression.Business\XslWidget", @$"{tempDir}\{canton}\Layout");

    var layoutDir = @$"{solutionDir}Impression.Business\XslLayout";

	var matchingXslFiles = GetFiles(@$"{layoutDir}\{canton}VotingCard*.xsl");
	foreach (var f in matchingXslFiles)
	{
    	CopyFile(@$"{layoutDir}\{f.GetFilename()}", @$"{tempDir}\{canton}\Layout\{f.GetFilename()}");
	}

	var matchingXslFoFiles = GetFiles(@$"{layoutDir}\{canton}VotingCard*Fo.xsl");
	foreach (var f in matchingXslFoFiles)
	{
    	CopyFile(@$"{layoutDir}\{f.GetFilename()}", @$"{tempDir}\{canton}\Layout\{f.GetFilename()}");
	}

    CopyFile(@$"{layoutDir}\DeliveryNote.xsl", @$"{tempDir}\{canton}\Layout\DeliveryNote.xsl");
    CopyFile(@$"{layoutDir}\DeliveryNoteFo.xsl", @$"{tempDir}\{canton}\Layout\DeliveryNoteFo.xsl");
    CopyFile(@$"{layoutDir}\PrintedCardList.xsl", @$"{tempDir}\{canton}\Layout\PrintedCardList.xsl");
    CopyFile(@$"{layoutDir}\PrintedCardListFo.xsl", @$"{tempDir}\{canton}\Layout\PrintedCardListFo.xsl");

    // Municipalities
    CreateDirectory(@$"{tempDir}\{canton}\Municipalities");
    CopyFile(@$"{businessXmlDir}\Municipalities\Municipalities.xsd", @$"{tempDir}\{canton}\Municipalities\Municipalities.xsd");
    CopyFile(@$"{businessXmlDir}\Municipalities\Municipalities{canton}.xml", @$"{tempDir}\{canton}\Municipalities\Municipalities{canton}.xml");

    // Work
    CreateDirectory(@$"{tempDir}\{canton}\Work");
});

Task("IncludeDependencies")
    .Does(() =>
{
    foreach (var thirdParty in thirdParties)
    {
        CreateDirectory(@$"{tempDir}\{canton}\3rdparty\{thirdParty}");
        CopyDirectory(@$"{thirdPartyDir}\{thirdParty}", @$"{tempDir}\{canton}\3rdparty\{thirdParty}");
    }
});

Task("ZipPackage")
    .Does(() =>
{	
    var package = @$"{outDir}\{packageName}.zip";
	if (FileExists(package))
    {
        DeleteFile(package);
    }
    Zip(@$"{tempDir}\{canton}", package);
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
        "Impression.UI",
    };

    foreach (var project in projects)
    {
        if(DirectoryExists(@$"{solutionDir}\{project}\bin"))
        {
            DeleteDirectory(@$"{solutionDir}\{project}\bin", new DeleteDirectorySettings { Recursive = true, Force = true });
        }
        if(DirectoryExists(@$"{solutionDir}\{project}\obj"))
        {
            DeleteDirectory(@$"{solutionDir}\{project}\obj", new DeleteDirectorySettings { Recursive = true, Force = true });
        }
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

Task("PrepareOutputFolder")
    .Does(() =>
{	
	var exeFile = @$"{vcpsExeFileName}-{version}.exe";
    MoveFile(@$"{tempDir}\Impression.UI.exe", @$"{tempDir}\{vcpsExeFileName}-{version}.exe");

	if(!debug)
	{
        if(!DirectoryExists(outDir))
        {
            CreateDirectory(outDir);
        }
		else if (FileExists(@$"{outDir}\{packageName}.zip"))
    	{
        	DeleteFile(@$"{outDir}\{packageName}.zip");
    	}
        CopyFile(@$"{tempDir}\{vcpsExeFileName}-{version}.exe", @$"{outDir}\{vcpsExeFileName}-{version}.exe");
	}

});

Task("Hash")
    .Does(() =>
{
    var hashAlgorithms = new HashAlgorithm[]
    {
        HashAlgorithm.MD5,
        HashAlgorithm.SHA256,
        HashAlgorithm.SHA512
    };
    var filePath = new FilePath("CHECKSUMS.md");
    var fileSystem = new FileSystem();
    using (var fileStream = fileSystem.GetFile(filePath).Open(FileMode.Create))
    {
        using (var streamWriter = new StreamWriter(fileStream, leaveOpen: false))
        {
            streamWriter.WriteLine("| Algorithme | File | Checksum |");
            streamWriter.WriteLine("|------------|------|----------|");
            foreach (var hashAlgorithm in hashAlgorithms)
            {
                var hash = CalculateFileHash(@$"{(tempDir)}\{vcpsExeFileName}-{version}.exe", hashAlgorithm).ToHex();
                Information($"{vcpsExeFileName}-{version}.exe {hashAlgorithm.ToString()}: {hash}");
                streamWriter.WriteLine("| " + hashAlgorithm.ToString() + " | " + $@"{vcpsExeFileName}-{version}.exe" + " | " + hash + " |");
            }
        }
    }
});

Task("Start")
    .Does(() =>
{
    RunTarget("CheckEnvironment");

    if(!debug)
    {
        RunTarget("Restore");
        RunTarget("Build");
        RunTarget("Test");
    }

    RunTarget("Clean");
    RunTarget("CleanTempDir");
    RunTarget("Publish");
	RunTarget("PrepareOutputFolder");
});

Task("Main")
    .Does(() =>
{
    RunTarget("ValidateArguments");
    RunTarget("CheckEnvironment");
    RunTarget("CheckThirdParties");

    RunTarget("CreatePackage");
    RunTarget("IncludeDependencies");

    if(!debug)
    {
        RunTarget("ZipPackage");
    }
});

Task("End").Does(() =>
{
    if(!debug)
    {
        RunTarget("CleanTempDir");
    }
});

//////////////////////////////////////////////////////////////////////
// EXECUTION
//////////////////////////////////////////////////////////////////////

RunTarget(target);
