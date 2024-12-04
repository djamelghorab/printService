namespace Impression.Business.Configuration.Interfaces;

public interface ICarteVoteConfig
{
    string XslFoPageBreakElection { get; }
    string XslFoPageBreakVote { get; }
    bool ElectionLegendeCumulEmplacementDebut { get; }
    string TextFormatIndicationVoteElectroniqueDE { get; }
    string TextFormatIndicationVoteElectroniqueFR { get; }
    string TextFormatIndicationVoteElectroniqueIT { get; }
    string TextFormatIndicationVoteElectroniqueRM { get; }
    string TextFormatDateFinUrneVoteCorrespondance { get; }
    string TextFormatIndicationDateFinUrneVoteElectroniqueDE { get; }
    string TextFormatIndicationDateFinUrneVoteElectroniqueFR { get; }
    string TextFormatIndicationDateFinUrneVoteElectroniqueIT { get; }
    string TextFormatIndicationDateFinUrneVoteElectroniqueRM { get; }
}
