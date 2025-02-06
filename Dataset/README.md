# Run Guide

The voting card print service must be installed on a Windows machine.
These instructions will allow you to test the voting card print service in a local development environment.
In order to facilitate the testing in a local development environment this guide simplifies certain configurations.
All keys, certificates and passwords provided are pre-generated for the purpose of these tests only.
This guide is a complement of the main README.md.

## Pre-requisites

Read the voting card print service [Building Guide](../Build/README.md) file to understand the prerequisites and the folder structure.
You will also need the file-cryptor.jar and the xml-signature.jar. Those jars are also already provided and can be found in the 
[package registry](https://gitlab.com/swisspost-evoting-int/e-voting/voting-card-print-service/-/packages).
A simple Dataset is provided and can be found [here](../Dataset).
The corresponding keystores can be found in the test repository of the e-voting system [here] (https://gitlab.com/swisspost-evoting/e-voting/evoting-e2e-dev/-/tree/master/testdata?ref_type=heads)

### Input Files Specifications

- configurations files
  - Must contain “configuration” in filename
  - All configuration files must be at the same level
  - Test sets must contain “test_control” in filename 
- evoting-print.xml
  - Must contain “evoting-print” in filename
  - There can be only one evoting-print

### Technical Specifications

|Hardware and software specifications||
|------|------|
|Operating system|Windows 10+|
|File system| NTFS|
|CPU| Intel Core i7 8 cores|
|RAM| 32 GB RAM ECC|
|.NET| .NET Desktop Runtime 8.0.400 64-bit|

## Configuration

Create a new directory, for example 'work,' on the same level of the VotingCardPrintService.exe. In this folder copy the
input files. You can also use the files provided in the Dataset directory.
Open the file VotingCardPrintService.config in order to:
- set the name of the new directory containing the input files in the `VCPS.Directory.ContestDir` key.
- set the path for the file-cryptor in the `VCPS.Encryption.FileCryptorPath` key.
  - file-cryptor takes a password as a parameter, we suggest to create a text file containing this passwort.
    The path for this file is then linked with the `VCPS.Encryption.EncryptionPassword` key.
    Password requirements are:
      - the size of the password is equal to or greater than 24
	  - the size of the password is equal to or smaller than 64
	  - the password contains at least one upper case letter
	  - the password contains at least one lower case letter
	  - the password contains at least one special character
	  - the password contains at least one digit
- set the path for the signature keystore in the `VCPS.Signature.SignatureKeyStore` key.
- set the path for the signature keystore password in the `VCPS.Signature.SignatureKeyStorePassword` key.
- set the path for the xml-signature.jar in the `VCPS.Signature.SignatureVerifyXmlSignatureTool` key.

For a correct generation of the print files, please install the provided [Fonts](../Font). Install is done with a right
click on the font and choosing install. An error will be raised for a missing Font

## Execution

Double click on the VotingCardPrintService.exe. The available languages on the UI are only French and German.
They can be chosen on the drop-down list on the top right.
In the central part are visible the different configuration files given as input. 
On the top left there is the play (start) button. Clicking this button will start the application and generate 
the output files.
On the left side a menu shows three different views:
- Application: is the default view, shows the current status of the application
- Error : Error(s) will be displayed here
- Warning : Warning(s) will be displayed here
Finally on the bottom part a progress bar shows the progress on the printing procedure.

By clicking on the play button the application will start processing the input files and generate the output files. 
The central and bottom part are also color coded:
- grey: initial standby
- orange : configuration file is being elaborated
- light blue: configuration file has been successfully processed
- green (progess-bar): process is successfully finished

### Logs

Application logs can be found in the Log directory. This directory is automatically created on the first run.

## Output

Once the process is successfully finished, the output can be found in a subdirectory called output.
Inside this directory are located the voting card in PDF and PS format.
Please note that every newly generated output will overwrite the existing one.
