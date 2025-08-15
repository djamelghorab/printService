# Changelog

## Release 3.3.1

Release 3.3.1 includes some feedback from the Federal Chancellery's mandated experts and other experts of the community.

Reease 3.3.1 incorporates the following improvements:
- Addressed the recommendation "Remove the configurability to disable the signature and the encryption" from report [#YWH-PGM2323-245](https://gitlab.com/swisspost-evoting/e-voting/e-voting-documentation/-/issues/72) and feedback from Thomas Haines
- Added a validation step to enforce the correct SDK version for builds
- Added a password validation check for the file-cryptor
- New functionality for generating images for postal Datamatrix codes (DMC)
- New functionality to manage multiple layouts for a single mandant
- Improved ordering of votations and elections in voting cards
- Minor layout improvements
- Minor improvements to GitLab publication
- Improvements to the build process

## Release 3.3.0

Release 3.3.0 includes some feedback from the Federal Chancellery's mandated experts and other experts of the community.

Release 3.3.0 incorporates the following improvements:
- Addressed recommandation from the report #YWH-PGM12823-8
- Support new versions of the input files configuration.xml and evoting-print.xml
- Minor improvements to VCPS configuration
- Updated dependencies and third-party libraries

## Release 3.2.0

Release 3.2.0 includes some feedback from the Federal Chancellery's mandated experts and other experts of the community.

Release 3.2.0 incorporates the following improvements:
- Addressed "Missing documentation" (feedback from Philippe Oechslin and Thomas Hofer, report vcps 3.1)
- Addressed "Configuration overengineering" (feedback from Philippe Oechslin and Thomas Hofer, report vcps 3.1)
- Addressed recommandation from the report #YWH-PGM12823-11
- Addressed recommandation from the report #YWH-PGM12823-2
- Minor improvements to VCPS configuration
- Minor improvements to the publication in GitLab

## Release 3.1.1

Release 3.1.1 includes some feedback from the Federal Chancellery's mandated experts and other experts of the community.

Release 3.1.1 incorporates the following improvements:
- Addressed recommandation from the report #YWH-PGM12823-3
- Addressed recommandation from the report #YWH-PGM12823-7
- Minor improvements to VCPS configuration
- Minor improvements to the publication in GitLab

## Release 3.1.0

Release 3.1.0 includes some feedback from the Federal Chancellery's mandated experts and other experts of the community.
We want to thank the experts for their high-quality, constructive remarks:
- Philippe Oechslin, Thomas Hofer (Objectif Securité)

Release 3.1.0 incorporates the following improvements:
- Addressed "update .Net Version" (feedback from Philippe Oechslin and Thomas Hofer, report vcps 3.1)
- Addressed recommandation from the report #YWH-PGM12823-4
- The encryption tool for generated files has been changed, replacing the third-party AxCrypt with the file-cryptor tool. This reduces reliance on external software and enhances security by using the AES-256 encryption algorithm
- The language for folder names, filenames, and all configuration names is now consistently in english 
- Improvements to VCPS configuration
- Updated dependencies and third-party libraries

## Release 3.0.0

Release 3.0.0 includes some feedback from the Federal Chancellery's mandated experts and other experts of the community.
We want to thank the experts for their high-quality, constructive remarks:
- Philippe Oechslin, Thomas Hofer (Objectif Securité)

Release 3.0.0 incorporates the following improvements:
- Addressed "Incorrect parameter handling could lead to command injection" (feedback from Philippe Oechslin and Thomas Hofer)
- Addressed "Some sensitive information might end up in logs" (feedback from Philippe Oechslin and Thomas Hofer)
- Addressed "Some XML files are encrypted when packaged" (feedback from Philippe Oechslin and Thomas Hofer)
- Addressed "Configuration overengineering" (feedback from Philippe Oechslin and Thomas Hofer)
- Addressed "Blank inheritance instead of simple check" (feedback from Philippe Oechslin and Thomas Hofer)
- Source code preparation for the publication
