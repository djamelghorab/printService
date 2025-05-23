# Voting Card Print Service of the Swiss Post Voting System

## What is the Content of this Repository?

The Voting Card Print Service is a standalone application designed to generate voting cards based on input files provided by the e-voting system.

Voting cards are created using specific configurations and predefined layouts tailored for each canton. Layouts and text elements can be customized for each voting event through a flexible configuration, ensuring compliance with all voting and election requirements.

**Input files:** 
- configuration.xml (not anonymized) [(link to evoting-config-6-0.xsd)](<https://gitlab.com/swisspost-evoting/e-voting/e-voting-libraries/-/blob/e-voting-libraries-1.4.4/e-voting-libraries-xml/src/main/resources/xsd/evoting-config-6-0.xsd?ref_type=tags>)
- evoting-print.xml [(link to evoting-print-1-3.xsd)](<https://gitlab.com/swisspost-evoting/e-voting/e-voting-libraries/-/blob/e-voting-libraries-1.4.4/e-voting-libraries-xml/src/main/resources/xsd/evoting-print-1-3.xsd?ref_type=tags>)

**Output files:**
- The application generates voting cards in PostScript and PDF formats, which can be printed and sent to voters by the canton. 
- The output files are encrypted to ensure that the voting cards cannot be altered before printing and signed to verify their authenticity.
- The application generates a printout containing the list of the certificates generated and a delivery note 

This component operates entirely within the canton's infrastructure on a computer that is not connected to the network.

**High-Level Overview of the Voting Card Print Service**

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
   - PDF/PS files are signed, compressed, and encrypted to ensure their security before being sent to the printers.

6. Printing:
   - Encrypted ZIP files containing signed PDF/PS files are sent to printing centers, which handle the decompression and decryption of the files for printing the voting cards.

 

## Changelog

An overview of all major changes within the published releases is available [here.](CHANGELOG.md)

## Build

The [building guide](./Build/README.md) contains detailed instructions on how to build the Voting Card Print Service.

## Reproducible Builds

We provide [reproducible builds](https://reproducible-builds.org/), allowing researchers to verify the path from source code to binaries. 

## Run a test
See this [guide](./Dataset/README.md) for instructions on how to run this application.

## Trusted Build and Deployement
The Swiss Post Voting System defines a trusted build and a trusted deployment to establish a robust chain of evidence, enabling comprehensive verification of the software's integrity and correctness, as you can read in this [concept](https://gitlab.com/swisspost-evoting/e-voting/e-voting-documentation/-/blob/master/Trusted-Build/Trusted%20Build%20of%20the%20Swiss%20Post%20Voting%20System.md?ref_type=heads).

The Voting Card Print Service as well as the XML Signature Tool and the File Cryptor Tool, as components of the Swiss Post Voting System, are part of this process. We rely on the [trusted build protocols](https://gitlab.com/swisspost-evoting/e-voting/e-voting-documentation/-/tree/master/Trusted-Build) to check the XML signature/file cryptor against the hash values of these protocols. 