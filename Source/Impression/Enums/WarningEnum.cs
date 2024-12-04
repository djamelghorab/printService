namespace Impression.Enums;

public enum WarningEnum
{
    CarteVoteConfigMergerFormatDateFromDesiredDayFailed,

    ConfigurationGravityVersionChooserTryDetermineVersion,

    CommuneMergerMergePrioriteAllerPrioriteAllerUnknown,
    CommuneMergerConvertPrioriteFailed,

    ElecteurECH0045DatTransformerCercleElectoralCommunalNoCercleElectoralCommunalFound,
    ElecteurECH0045DatTransformerDistrictByCercleElectoralCommunalNoDistrictFound,
    ElecteurECH0045DatTransformerCountryCodeIso2Null,
    ElecteurECH0045DatTransformerUnableToUnderstandCodeCountryIso2,

    ElecteurGravityTransformerUnknownTypeElecteur,
    ElecteurGravityTransformerVoterIsNull,
    ElecteurGravityTransformerLangRomanchHasBeenReplacedByFrancais,
    AdresseGravityTransformerAdressesLessThanMinimum,
    AdresseGravityTransformerAdressesMoreThanMaximum,

    ElectionGravityTransformerElectionNumberOfMandateInvalid,
    ElectionGravityTransformerListeListOrderOfPrecedenceConversionFailed,

    ElecteurGravityTransformerLastNameAndFirstNameAreMissing,
    ElecteurGravityTransformerLastNameIsMissing,
    ElecteurGravityTransformerFirstNameIsMissing,
    ElecteurGravityTransformerBelowNameLineIsMissing,

    AdresseGravityTransformerUnableToUnderstandCodeCountryIso2,
    AdresseGravityTransformerCourtesyTitleNotFound,
    AdresseGravityTransformerStreetIsMissing,

    ScrutinMergerCandidatTypeUnknown,
    ScrutinMergerLabelLanguageValueNotFound,
    ScrutinMergerNomPrenomIsLong,

    FopPsRendererCommandCharacterNotAvailable,
    DatamatrixRendererFribourgAnnexeParseError,
    VotationGravityTransformerIncorrectNumberOfAnswers,
}
