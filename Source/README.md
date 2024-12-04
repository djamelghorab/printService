# Voting Card Print Service

The Voting Card Print Service is a Windows desktop application that generates civic ability certificates.
The software accepts XML data files as input and output PostScript and PDF files.

### Main technologies

- Windows Presentation Foundation
- Microsoft .NET

# Launch the project

Follow these steps to launch the .NET solution.

## IDE

Install Microsoft Visual Studio 2022 with **.NET desktop development** workload.

## Java

Install Java version 17+ and set the JAVA_HOME environment variable.

## Install third-party dependencies

Follow the **Dependencies** chapter of the README.md in the **/Build** directory in order to install third-party dependencies.

## Fonts

Install fonts in the **/Font** directory. They must be installed for all users (as administrator).

## Configure application

Find the app configuration file in **/Source/Impression.Config/App.config**. Set **Impression.BaseDir** parameter to match the directory where you extracted the source code (Direcory containing /Source, /3rdparty, /Image).

### Configure the signature tool

If you enable the verification and generation of signatures with the **Impression.Signature.Enabled** parameter, you must configure the following parameters:

	Impression.Signature.KeyStore
	Impression.Signature.KeyStorePassword
	Impression.Signature.Verify.XmlSignatureTool

## Configure logs (optionnal)

By default the logs are written to **C:/Temp/**. If you want to change this, you can configure the log with the configuration file in **/Source/Impression.Config/Log4net.config**.

## Launch

1. Open **/Source/Impression.sln**
2. Select **Impression.UI** as startup project
3. Start **Impression.UI**
