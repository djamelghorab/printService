using Impression.Bo.CarteVote;
using Impression.Business.Configuration.Interfaces;
using Impression.Business.Utils.Ext;
using Impression.Contract;
using Impression.Enums;


namespace Impression.Business.Image;

public class ImageMergerPoste : IImageMerger
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ImageMergerPoste));

    private readonly IImageMergerConfig _imageMergerConfig;

    public ImageMergerPoste(IImageMergerConfig imageMergerConfig)
    {
        _imageMergerConfig = imageMergerConfig;

        Ensure.IsNotNull(_imageMergerConfig.ImageCanton, ErrorEnum.ImageMergerPosteCtorImageCantonNull);
        Ensure.IsNotNull(_imageMergerConfig.ImageAllerPriorityA, ErrorEnum.ImageMergerPosteCtorImageAllerPriorityANull);
        Ensure.IsNotNull(_imageMergerConfig.ImageRetourNePasAffranchirPayeeSuisseA, ErrorEnum.ImageMergerPosteCtorImageRetourNePasAffranchirPayeeSuisseANull);

        Logger.Info("ImageMergerPoste config");
        Logger.Info("ImageCanton                            : [{0}]", _imageMergerConfig.ImageCanton);
        Logger.Info("ImageAllerPriorityA                    : [{0}]", _imageMergerConfig.ImageAllerPriorityA);
        Logger.Info("ImageRetourNePasAffranchirPayeeSuisseA : [{0}]", _imageMergerConfig.ImageRetourNePasAffranchirPayeeSuisseA);
    }

    public void Merge(CarteVote carteVote)
    {
        Logger.Info("Merge [Reference: {0}]", carteVote.Reference);

        carteVote.ImageCanton = _imageMergerConfig.ImageCanton.FopPath();
        carteVote.ImageAllerPriority = _imageMergerConfig.ImageAllerPriorityA.FopPath();
        carteVote.ImageRetourPriority = _imageMergerConfig.ImageRetourNePasAffranchirPayeeSuisseA.FopPath();
    }
}
