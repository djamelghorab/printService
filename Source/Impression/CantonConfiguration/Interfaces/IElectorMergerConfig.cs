namespace Impression.CantonConfiguration.Interfaces;

public interface IElectorMergerConfig
{
    string TextReturnAddress { get; }
    string TextWatermark { get; }

    string TextLegalInformationDE { get; }
    string TextLegalInformationFR { get; }
    string TextLegalInformationIT { get; }
    string TextLegalInformationRM { get; }

    string TextChoiceReturnCodesDE { get; }
    string TextChoiceReturnCodesFR { get; }
    string TextChoiceReturnCodesIT { get; }
    string TextChoiceReturnCodesRM { get; }
}
