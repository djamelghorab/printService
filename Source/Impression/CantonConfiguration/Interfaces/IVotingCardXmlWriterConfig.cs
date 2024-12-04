using System.Text;

namespace Impression.CantonConfiguration.Interfaces;

public interface IVotingCardXmlWriterConfig
{
    int XslFoPageNumberStartAt { get; }
    int XslFoPagesBannerStart { get; }
    int XslFoPagesBannerEnd { get; }
    Encoding CardXmlEncoding { get; }
    bool CardXmlIndent { get; }
    bool CardXmlAsync { get; }
}