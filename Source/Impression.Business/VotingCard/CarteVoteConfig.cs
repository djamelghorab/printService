using System.Collections.Generic;

namespace Impression.Business.VotingCard;

public class CarteVoteConfig
{
    public XslFoPageBreakVoteElectionConfig XslFoPageBreakElectionConfig { get; set; }
    public XslFoPageBreakVoteElectionConfig XslFoPageBreakVoteConfig { get; set; }
    public bool ElectionLegendeCumulEmplacementDebut { get; set; }
    public string TextFormatIndicationVoteElectroniqueDE { get; set; }
    public string TextFormatIndicationVoteElectroniqueFR { get; set; }
    public string TextFormatIndicationVoteElectroniqueIT { get; set; }
    public string TextFormatIndicationVoteElectroniqueRM { get; set; }
    public string TextFormatDateFinUrneVoteCorrespondance { get; set; }
    public string TextFormatIndicationDateFinUrneVoteElectroniqueDE { get; set; }
    public string TextFormatIndicationDateFinUrneVoteElectroniqueFR { get; set; }
    public string TextFormatIndicationDateFinUrneVoteElectroniqueIT { get; set; }
    public string TextFormatIndicationDateFinUrneVoteElectroniqueRM { get; set; }
}

public class XslFoPageBreakVoteElectionConfig
{
    public bool WildCardAllSpecified { get; set; }
    public bool WildCardAllValue { get; set; }
    public Dictionary<string, bool> PageBreaksById { get; set; }
}