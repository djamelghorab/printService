namespace Impression.Business.Configuration.Interfaces;

public interface IPsPostProcessorConfig
{
    string PsNumerotationRegex { get; }
    string PsSecondeNumerotationRegex { get; }
    int PsNumerotationReset { get; }
}
