# Run Guide

The voting card print service must be installed on a Windows machine.
These instructions will allow you to test the voting card print service in a local development environment.
In order to facilitate the testing in a local development environment this guide simplifies certain configurations.
All keys, certificates and passwords provided are pre-generated for the purpose of these tests only.
This guide complements the main README.md.

## Pre-requisites

Read the voting card print service [Building Guide](../Build/README.md) to understand the prerequisites and the folder structure.
You will also need the file-cryptor-x.x.x.x-runnable.jar and the xml-signature-x.x.x.x-runnable.jar. Those jars are also already provided and can be found in the [package registry](https://gitlab.com/swisspost-evoting/e-voting/voting-card-print-service/-/packages).
A simple Dataset is composed of two files, namely the configuration file: [configuration.xml](https://gitlab.com/swisspost-evoting/e-voting/testdata/-/blob/master/election-events/Post_E2E_DEV/D1/data-integration-service/configuration.xml?ref_type=heads) and the printing file: [evoting-print_NE_20231124_TT05.xml](https://gitlab.com/swisspost-evoting/e-voting/testdata/-/blob/master/election-events/Post_E2E_DEV/D1/secure-data-manager-setup/evoting-print_NE_20231124_TT05.xml?ref_type=heads).
The corresponding keystores can be found in the test repository of the e-voting system [here](https://gitlab.com/swisspost-evoting/e-voting/testdata/-/tree/master/direct-trust/printing-service?ref_type=heads).

### Input Files Specifications

- configurations files
  - Filenames must start with “configuration”
  - All configuration files must be in the same directory
  - Test sets must contain “test_control” in filename 
  - Files must end with .xml
- evoting-print.xml
  - Filename must start with “evoting-print_”
  - There can be only one evoting-print
- allowed characters are [a-z][A-Z] and .-_

### Technical Specifications

|Hardware and software specifications||
|------|------|
|Operating system|Windows 10+|
|File system| NTFS|
|CPU| Intel Core i7 8 cores|
|RAM| 32 GB RAM ECC|


## Configuration

Unzip `vcps-x.x.x-swisspost.zip` and move `VotingCardPrintServce-x.x.x.exe` inside.

Create a new directory, for example 'Work,' on the same level of the VotingCardPrintService.exe. In this folder copy the
input files. You can also use the files mentioned in the [pre-requisites](#Pre-requisites).
Open the file VotingCardPrintService.config in order to:
- set the name of the new directory containing the input files in the `VCPS.Directory.ContestDir` key.
- set the path for the file-cryptor in the `VCPS.Encryption.FileCryptorPath` key.
  - file-cryptor takes a password as a parameter, we suggest to create a text file containing this password.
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
click on the font and choosing "install for all users". An error will be raised for a missing Font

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
- green (progress-bar): process is successfully finished

### Logs

Logs are stored in the Log directory, which is created automatically on the first run.

## Output

After successful execution, output files are saved in the output subdirectory.
This includes voting cards in PDF and PS formats.
Please note that every newly generated output will overwrite the existing one.
