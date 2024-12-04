namespace Impression.Business.Configuration.Interfaces;

public interface IImageMergerConfig
{
    string ImageCanton { get; }
    string ImageCommune { get; }
    string ImageCommuneSuisseEtranger { get; }
    string ImageAllerPriorityA { get; }
    string ImageAllerPriorityB { get; }
    string ImageRetourVide { get; }
    string ImageRetourVeuillezAffranchir { get; }
    string ImageRetourNePasAffranchirA { get; }
    string ImageRetourNePasAffranchirPayeeSuisseA { get; }
    string ImageRetourNePasAffranchirPayeeSuisseB { get; }
    string ImageRetourDiePostECRNePasAffranchir { get; }
    string ImageRetourDiePostBGASNichtFrankierenFett { get; }
}