using System.Text;

namespace Impression.Business.Configuration.Interfaces;

public interface ICarteVoteXmlWriterConfig
{
    int XslFoPageNumberStartAt { get; }
    int XslFoPagesBannerStart { get; }
    int XslFoPagesBannerEnd { get; }
    Encoding CarteXmlEncoding { get; }
    bool CarteXmlIndent { get; }
    bool CarteXmlAsync { get; }
}