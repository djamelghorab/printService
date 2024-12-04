namespace Impression.Business.Configuration.Interfaces;

public interface IElecteurMergerConfig
{
    string ImageDir { get; }
    string ImageCommune { get; }
    string ImageCanton { get; }
    string ImageAllerPriorityA { get; }
    string ImageAllerPriorityB { get; }
    string ImageDatamatrixRetour { get; }
    string ImageArrow { get; }
    string ImageArrowUp { get; }

    string ImageCodeDInitialisation { get; }
    string ImageCodeDeConfirmation { get; }
    string ImageCodeDeFinalisation { get; }
    string ImageCodeDeVerification { get; }

    string XslFoPapierCarteColor { get; }
    string TextAdresseDeRetour { get; }
    string TextWatermark { get; }

    string TextInformationsLegalesDE { get; }
    string TextInformationsLegalesFR { get; }
    string TextInformationsLegalesIT { get; }
    string TextInformationsLegalesRM { get; }

    string TextVerificationCodesDE { get; }
    string TextVerificationCodesFR { get; }
    string TextVerificationCodesIT { get; }
    string TextVerificationCodesRM { get; }

    string TextAffranchirEnveloppeA { get; }
    string TextAffranchirEnveloppeB { get; }
}
