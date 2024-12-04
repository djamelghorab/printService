# Reproducible Build

We provide reproducible builds for the Voting Card Print Service, allowing researchers to verify the path from source code to binaries. Here you'll find the steps to reproduce the build with the Cake (C# Make) build scripts. The scripts are intended to run on Windows.

# 1. Dependencies

The software is based on third-party dependencies such as Apache FOP and GhostScript. The **install-build.cake** script downloads these dependencies into the **/3rdparty** folder.

## Install dotnet

Install .NET SDK version **8.0.302** from [Microsoft official website](https://dotnet.microsoft.com/en-us/download/dotnet/8.0). 

Make sure this version of dotnet is available in your path with the correct version. The local version of dotnet is defined in the [global.json file](https://learn.microsoft.com/en-us/dotnet/core/tools/global-json).

```sh
dotnet --version
```

## Install 7-Zip and configure the environment variables

Install 7-Zip version **24.07** from [7-Zip official website](https://7-zip.org/).

By default, the software is installed at **C:\Program Files\7-Zip**.

Add this path, or the one in which the software has been installed, to the PATH system variables.

You can check the installation and the configuration by running this command:

```sh
7z
```

## Launch the script for installing dependencies

In the current directory run the **install-build.cake.bat** script by double clicking it.


# 2. Build

## Prerequisites for reproducible build

In order to verify the hash, the source code on your machine should be exempt of any modifications.
You **must** have the parent folder directly at the root of your Windows C drive. Folder hierarchy and naming must strictly follow:

```
C:
+-- vcps-source-code-x.x.x
    +-- 3rdparty
    +-- Build
        +-- YOU ARE HERE
    +-- Dataset
    +-- Doc
    +-- Font
    +-- Image
    +-- Source
```

## Launch the script for building the application

In the current directory run the **build.bat** script by double clicking it.

### Output

The result is available in the **vcps-x.x.x.zip** file of the current directory.

## Verify the hashes

Unzip the result and get the hash of the executable file with this command:

```sh
certutil -hashfile VotingCardPrintService.exe SHA256
```

Compare the output of this command to the hash provided by Swiss Post.