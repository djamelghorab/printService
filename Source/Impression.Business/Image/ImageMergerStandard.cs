using Impression.Bo.CarteVote;
using Impression.Bo.EvotingConfig.Register;
using Impression.Business.Configuration.Interfaces;
using Impression.Business.Utils.Ext;
using Impression.Contract;
using Impression.Enums;


namespace Impression.Business.Image;

public class ImageMergerStandard : IImageMerger
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ImageMergerStandard));

    private readonly IImageMergerConfig _imageMergerConfig;

    public ImageMergerStandard(IImageMergerConfig imageMergerConfig)
    {
        _imageMergerConfig = imageMergerConfig;

        Ensure.IsNotNull(_imageMergerConfig.ImageCanton, ErrorEnum.ImageMergerStandardCtorImageCantonNull);
        Ensure.IsNotNull(_imageMergerConfig.ImageCommune, ErrorEnum.ImageMergerStandardCtorImageCommuneNull);
        Ensure.IsNotNull(_imageMergerConfig.ImageAllerPriorityA, ErrorEnum.ImageMergerStandardCtorImageAllerPriorityANull);
        Ensure.IsNotNull(_imageMergerConfig.ImageAllerPriorityB, ErrorEnum.ImageMergerStandardCtorImageAllerPriorityBNull);
        Ensure.IsNotNull(_imageMergerConfig.ImageRetourVeuillezAffranchir, ErrorEnum.ImageMergerStandardCtorImageRetourVeuillezAffranchirNull);
        Ensure.IsNotNull(_imageMergerConfig.ImageRetourNePasAffranchirA, ErrorEnum.ImageMergerStandardCtorImageRetourNePasAffranchirANull);
        Ensure.IsNotNull(_imageMergerConfig.ImageRetourNePasAffranchirPayeeSuisseA, ErrorEnum.ImageMergerStandardCtorImageRetourNePasAffranchirPayeeSuisseANull);
        Ensure.IsNotNull(_imageMergerConfig.ImageRetourNePasAffranchirPayeeSuisseB, ErrorEnum.ImageMergerStandardCtorImageRetourNePasAffranchirPayeeSuisseBNull);
        Ensure.IsNotNull(_imageMergerConfig.ImageRetourDiePostECRNePasAffranchir, ErrorEnum.ImageMergerStandardCtorImageRetourDiePostECRNePasAffranchirNull);

        Logger.Info("ImageMergerStandard config");
        Logger.Info("ImageCanton                            : [{0}]", _imageMergerConfig.ImageCanton);
        Logger.Info("ImageCommune                           : [{0}]", _imageMergerConfig.ImageCommune);
        Logger.Info("ImageAllerPriorityA                    : [{0}]", _imageMergerConfig.ImageAllerPriorityA);
        Logger.Info("ImageAllerPriorityB                    : [{0}]", _imageMergerConfig.ImageAllerPriorityB);
        Logger.Info("ImageRetourVeuillezAffranchir          : [{0}]", _imageMergerConfig.ImageRetourVeuillezAffranchir);
        Logger.Info("ImageRetourNePasAffranchirA            : [{0}]", _imageMergerConfig.ImageRetourNePasAffranchirA);
        Logger.Info("ImageRetourNePasAffranchirPayeeSuisseA : [{0}]", _imageMergerConfig.ImageRetourNePasAffranchirPayeeSuisseA);
        Logger.Info("ImageRetourNePasAffranchirPayeeSuisseB : [{0}]", _imageMergerConfig.ImageRetourNePasAffranchirPayeeSuisseB);
        Logger.Info("ImageRetourDiePostECRNePasAffranchir   : [{0}]", _imageMergerConfig.ImageRetourDiePostECRNePasAffranchir);
    }

    public void Merge(CarteVote carteVote)
    {
        if (carteVote == null)
        {
            return;
        }

        Logger.Info("Merge [Reference: {0}]", carteVote.Reference);

        SetImageCantonOrCommune(carteVote);
        SetImageAllerPriority(carteVote);
        SetImageRetourPriority(carteVote);
    }

    internal void SetImageCantonOrCommune(CarteVote carteVote)
    {
        string image;
        if (carteVote.TypeElecteur == VoterType.SuisseEtranger && (!string.IsNullOrEmpty(_imageMergerConfig.ImageCommuneSuisseEtranger)))
        {
            image = _imageMergerConfig.ImageCommuneSuisseEtranger;
        }
        else
        {
            if (string.IsNullOrEmpty(carteVote.NoOfsCommune))
            {
                Logger.Error(ErrorEnum.ImageMergerStandardNoOfsCommuneIsNullOrEmpty,
                    "Voter Identification : [{0}]", carteVote.VoterIdentification);
                carteVote.ImageCommune = string.Empty;
                return;
            }

            image = string.Format(_imageMergerConfig.ImageCommune, carteVote.NoOfsCommune);
        }

        carteVote.ImageCommune = image.FopPath();
    }

    private void SetImageAllerPriority(CarteVote carteVote)
    {
        string image;
        switch (carteVote.PrioriteAller)
        {
            case PrioriteAllerEnum.A:
                image = _imageMergerConfig.ImageAllerPriorityA;
                break;
            case PrioriteAllerEnum.B:
                image = _imageMergerConfig.ImageAllerPriorityB;
                break;
            default:
                image = _imageMergerConfig.ImageAllerPriorityB;
                break;
        }

        carteVote.ImageAllerPriority = image.FopPath();
    }

    private void SetImageRetourPriority(CarteVote carteVote)
    {
        string image;
        switch (carteVote.PrioriteRetour)
        {
            case PrioriteRetourEnum.PasDImage:
                image = _imageMergerConfig.ImageRetourVide;
                break;
            case PrioriteRetourEnum.VeuillezAffranchir:
                image = _imageMergerConfig.ImageRetourVeuillezAffranchir;
                break;
            case PrioriteRetourEnum.NePasAffranchirA:
                image = _imageMergerConfig.ImageRetourNePasAffranchirA;
                break;
            case PrioriteRetourEnum.NePasAffranchirPayeeSuisseA:
                image = _imageMergerConfig.ImageRetourNePasAffranchirPayeeSuisseA;
                break;
            case PrioriteRetourEnum.NePasAffranchirPayeeSuisseB:
                image = _imageMergerConfig.ImageRetourNePasAffranchirPayeeSuisseB;
                break;
            case PrioriteRetourEnum.DiePostECRNePasAffranchir:
                image = _imageMergerConfig.ImageRetourDiePostECRNePasAffranchir;
                break;
            case PrioriteRetourEnum.DiePostBGASNichtFrankierenFett:
                image = _imageMergerConfig.ImageRetourDiePostBGASNichtFrankierenFett;
                break;
            default:
                image = _imageMergerConfig.ImageRetourVeuillezAffranchir;
                break;
        }

        carteVote.ImageRetourPriority = image.FopPath();
    }
}
