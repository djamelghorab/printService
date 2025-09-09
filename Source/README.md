# How to compile the VCPS project in Microsoft Visual Studio

Follow these steps to build and run the .NET solution in Microsoft Visual Studio.

## Install the Integrated Development Environment (IDE)

Install Microsoft Visual Studio 2022 with the **.NET desktop development** workload.

## Install Third-party Dependencies

Follow the instructions in the "Dependencies" chapter of the `README.md` file located in the `/Build` directory to install the necessary third-party dependencies.

## Install Fonts

Install the fonts in the `/Font` directory. Make sure to install them for all users (requires administrator rights).

## Configure the Application

Locate the application configuration file: `/Source/Impression.Config/VotingCardPrintService.config`.
Adapt this file according to the following chapters.

### Configure the base directory
Set the parameter `VCPS.Directory.BaseDir` to match the directory where you extracted the source code. This directory must include /Source, /3rdparty, /Image.

### Configure Signatures

Set the following parameters for signature verification and generation:

| **Parameter Key**                                | **Description**                                        |
| ------------------------------------------------ | ------------------------------------------------------ |
| `VCPS.Signature.SignatureKeyStore`               | Path to the `.p12` keystore file                       |
| `VCPS.Signature.SignatureKeyStorePassword`       | Path to a `.txt` file containing the keystore password |
| `VCPS.Signature.SignatureVerifyXmlSignatureTool` | Path to the xml-signature `.jar` file                |

### Configure Encryption

Set the following parameters for encryption of the output files:

| **Parameter Key**                    | **Description**                                          |
| ------------------------------------ | -------------------------------------------------------- |
| `VCPS.Encryption.EncryptionPassword` | Path to a `.txt` file containing the encryption password |
| `VCPS.Encryption.FileCryptorPath`    | Path to the file-cryptor `.jar` file                   |

### Configure Logs (optional)

By default, logs are written to `C:/Temp/`. To change this, modify the logging configuration in the file `/Source/Impression.Config/Log4net.config`.

## Launch the Project

1. Open the solution file `/Source/Impression.sln`
2. Select **Impression.UI** as startup project
3. Start the project by running **Impression.UI**
