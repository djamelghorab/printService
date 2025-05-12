# Building Guide

## Reproducible Build

We provide reproducible builds for the Voting Card Print Service, allowing researchers to verify the path from source code to binaries. Follow these steps to reproduce the build using the Cake (C# Make) build scripts. The scripts are designed to run on Windows.


## Prerequisites

The software relies on third-party dependencies such as Apache FOP and GhostScript. Run the `download-dependencies.bat` script to download these dependencies into the `/3rdparty` folder.


### Install .NET

Install the .NET SDK version from the [Microsoft official website](https://dotnet.microsoft.com/en-us/download/dotnet/8.0). 

Ensure this version of `dotnet` is available in your system's PATH. The required version is specified in the [global.json](./global.json) file. 

Check your installation with the following command:

```sh
dotnet --version
```


### Install 7-Zip and Configure Environment Variables

Download and install **7-Zip version 24.08** from the [official 7-Zip website](https://7-zip.org/).

By default, 7-Zip is installed at `C:\Program Files\7-Zip`.

Add the installation path to your system's `PATH` environment variables.

Verify the installation and configuration by running this command:

```sh
7z
```

### Install Dependencies

Run the `download-dependencies.bat` script via command line with `.\dependencies.bat`.

## Build

### Build the application

Run the `build-swisspost.bat` script by double clicking it in the current directory.


#### Output

The resulting build will be available as a `.zip` in the current directory: `vcps-x.x.x-swisspost.zip`


### Verify the hashes

Unzip the resulting files
Calculate the hash of the executable file by using the following command:

```sh
certutil -hashfile VotingCardPrintService.exe SHA256
```

Compare the output of this command with the hash provided by Swiss Post.