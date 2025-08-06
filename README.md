# Voting Card Print Service of the Swiss Post Voting System

## What is the Content of this Repository?

The Voting Card Print Service is a standalone application designed to generate voting cards based on input files provided by the e-voting system.

Voting cards are created using specific configurations and predefined layouts tailored for each canton. Layouts and text elements can be customized for each voting event through a flexible configuration, ensuring compliance with all voting and election requirements.

## Input files:

- configuration.xml (not anonymized) [(link to evoting-config-7-0.xsd)](<https://gitlab.com/swisspost-evoting/e-voting/e-voting-libraries/-/blob/e-voting-libraries-1.5.0/e-voting-libraries-xml/src/main/resources/xsd/evoting-config-7-0.xsd>)
- evoting-print.xml [(link to evoting-print-2-0.xsd)](<https://gitlab.com/swisspost-evoting/e-voting/e-voting-libraries/-/blob/e-voting-libraries-1.5.0/e-voting-libraries-xml/src/main/resources/xsd/evoting-print-2-0.xsd>)

## Output files:

- The application generates voting cards in PostScript and PDF formats, which can be printed and sent to voters by the canton.
- The output files are symmetrically encrypted and digitally signed:
  - The digital signature ensures integrity and authenticity of the voting cards before printing.
    - The print office verifies the signature using a trusted certificate.
    - The encryption password is sent by the canton to the print office via a secure out-of-band channel.
    - The [PDF Verification Service.](https://gitlab.com/swisspost-evoting/e-voting/pdf-verification-service) facilitates decryption and signature verification at the print office.
- The application generates a printout containing the list of the certificates generated and a delivery note.

## High-Level Overview of the Voting Card Print Service

The Voting Card Print Service software involves several key steps in the voting card printing process, from the XML input files to the files delivered to the printers. Here are the main steps:

1. Reading and Verifying Signatures:
   - XML files containing voter data and voting codes are checked for integrity and authenticity.

2. .NET Transformation:
   - Voter data is transformed into temporary XML files containing all the necessary information for printing the voting cards.

3. XSL Transformation:
   - Temporary XML files are formatted for printing using XSL files specific to each canton.

4. PDF Conversion:
   - XSL-FO files are converted into PDF or PostScript (PS) files using solutions like Apache FOP and GhostScript.

5. Signing, Compression, and Encryption:
   - PDF/PS files are encrypted and signed before being sent to the printers.

6. Printing:
   - Encrypted ZIP files containing digitally signed PDF/PS files are sent to the print office.

## Security Considerations

- The Voting Card Print Service is usually operated by the same people handling the setup component
- The Voting Card Print Service runs on a hardened offline machine, subject to a strict four-eyes principle
- The Voting Card Print Service receives the input data from a trusted channel

## Changelog

An overview of all major changes within the published releases is available [here.](CHANGELOG.md)

## Build

The [building guide](./Build/README.md) contains detailed instructions on how to build the Voting Card Print Service.

## Reproducible Builds

We provide [reproducible builds](https://reproducible-builds.org/), allowing researchers to verify the path from source code to binaries.

## Run a test

See this [guide](./RUNGUIDE.md) for instructions on how to run this application.

## Trusted Build and Deployement

The Swiss Post Voting System defines a trusted build and a trusted deployment to establish a robust chain of evidence, enabling comprehensive verification of the software's integrity and correctness, as you can read in this [concept](https://gitlab.com/swisspost-evoting/e-voting/e-voting-documentation/-/blob/master/Trusted-Build/Trusted%20Build%20of%20the%20Swiss%20Post%20Voting%20System.md?ref_type=heads).

The Voting Card Print Service as well as the XML Signature Tool and the File Cryptor Tool, as components of the Swiss Post Voting System, are part of this process. We rely on the [trusted build protocols](https://gitlab.com/swisspost-evoting/e-voting/e-voting-documentation/-/tree/master/Trusted-Build) to check the XML signature/file cryptor against the hash values of these protocols.
