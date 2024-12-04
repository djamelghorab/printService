using Impression.Business.Configuration.Interfaces;
using Impression.Enums;
using System.Collections.Generic;

namespace Impression.Business.VotingCard;

public class CarteVoteConfigReader
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(CarteVoteConfigReader));

    public CarteVoteConfig Read(ICarteVoteConfig config)
    {
        var result = new CarteVoteConfig
        {
            XslFoPageBreakElectionConfig = ReadXslFoPageBreakVoteElectionConfig(config.XslFoPageBreakElection),
            XslFoPageBreakVoteConfig = ReadXslFoPageBreakVoteElectionConfig(config.XslFoPageBreakVote),
            ElectionLegendeCumulEmplacementDebut = config.ElectionLegendeCumulEmplacementDebut,
            TextFormatIndicationVoteElectroniqueDE = config.TextFormatIndicationVoteElectroniqueDE,
            TextFormatIndicationVoteElectroniqueFR = config.TextFormatIndicationVoteElectroniqueFR,
            TextFormatIndicationVoteElectroniqueIT = config.TextFormatIndicationVoteElectroniqueIT,
            TextFormatIndicationVoteElectroniqueRM = config.TextFormatIndicationVoteElectroniqueRM,
            TextFormatDateFinUrneVoteCorrespondance = config.TextFormatDateFinUrneVoteCorrespondance,
            TextFormatIndicationDateFinUrneVoteElectroniqueDE = config.TextFormatIndicationDateFinUrneVoteElectroniqueDE,
            TextFormatIndicationDateFinUrneVoteElectroniqueFR = config.TextFormatIndicationDateFinUrneVoteElectroniqueFR,
            TextFormatIndicationDateFinUrneVoteElectroniqueIT = config.TextFormatIndicationDateFinUrneVoteElectroniqueIT,
            TextFormatIndicationDateFinUrneVoteElectroniqueRM = config.TextFormatIndicationDateFinUrneVoteElectroniqueRM,
        };

        return result;
    }

    private XslFoPageBreakVoteElectionConfig ReadXslFoPageBreakVoteElectionConfig(string pageBreakConfig)
    {
        var result = new XslFoPageBreakVoteElectionConfig()
        {
            WildCardAllSpecified = false,
            WildCardAllValue = false,
            PageBreaksById = new Dictionary<string, bool>(),
        };

        if (string.IsNullOrEmpty(pageBreakConfig))
        {
            return result;
        }

        string[] values = pageBreakConfig.Split(';');

        if (values.Length % 2 != 0)
        {
            Logger.Error(ErrorEnum.CarteVoteConfigReaderReadXslFoPageBreakVoteElectionConfigOddValues,
                "CSV : [{0}]",
                pageBreakConfig);
        }

        int i = 0;
        while (i + 1 < values.Length)
        {
            string id = values[i];
            string value = values[i + 1];

            bool succeed = bool.TryParse(value, out bool boolValue);

            if (!succeed)
            {
                Logger.Error(ErrorEnum.CarteVoteConfigReaderReadXslFoPageBreakVoteElectionConfigTryParseError,
                    "Value : [{0}]",
                    value);
            }

            if (id == "*")
            {
                result.WildCardAllSpecified = true;
                result.WildCardAllValue = boolValue;
                return result;
            }

            result.PageBreaksById.Add(id, boolValue);
            i += 2;
        }

        return result;
    }
}