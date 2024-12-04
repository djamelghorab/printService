using Impression.Bo.EvotingConfig.Register;
using Impression.Bo.VotingCard;
using Impression.Business.Utils.Ext;
using Impression.CantonConfiguration.Interfaces;

namespace Impression.Business.EvotingConfig.Register;

public class VotersMerger
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(VotersMerger));

    private readonly IElectorMergerConfig _electorMergerConfig;
    private readonly IImageMergerConfig _imageMergerConfig;
    private readonly IDirectoryConfig _directoryConfig;

    public VotersMerger(
        IElectorMergerConfig electorMergerConfig,
        IImageMergerConfig imageMergerConfig,
        IDirectoryConfig directoryConfig)
    {
        _electorMergerConfig = electorMergerConfig;
        _imageMergerConfig = imageMergerConfig;
        _directoryConfig = directoryConfig;
    }

    public bool MergeVoter(VotingCardLayout votingCardLayout, VoterBo voter)
    {
        Logger.Debug("Merge [Voter : {0}]", voter.VoterIdentification);

        votingCardLayout.VoterPosition = voter.Position;

        votingCardLayout.FirstName = string.IsNullOrEmpty(voter.FirstName) ? string.Empty : voter.FirstName;
        votingCardLayout.LastName = string.IsNullOrEmpty(voter.LastName) ? string.Empty : voter.LastName;
        votingCardLayout.StreetHouseNumberDwellingNumber = string.IsNullOrEmpty(voter.StreetHouseNumberDwellingNumber) ? string.Empty : voter.StreetHouseNumberDwellingNumber;
        votingCardLayout.PostOfficeBox = string.IsNullOrEmpty(voter.PostOfficeBox) ? string.Empty : voter.PostOfficeBox;
        votingCardLayout.ZipCode = string.IsNullOrEmpty(voter.ZipCode) ? string.Empty : voter.ZipCode;
        votingCardLayout.Town = string.IsNullOrEmpty(voter.Town) ? string.Empty : voter.Town;
        votingCardLayout.Country = string.IsNullOrEmpty(voter.Country) ? string.Empty : voter.Country;

        votingCardLayout.CourtesyTitle = voter.CourtesyTitle;
        votingCardLayout.VoterType = voter.VoterType;
        votingCardLayout.MunicipalityId = voter.MunicipalityId ?? string.Empty;
        votingCardLayout.MunicipalityName = voter.MunicipalityName;
        votingCardLayout.LastNameFirstName = voter.LastNameFirstName;
        votingCardLayout.AddressSpace1 = voter.AddressSpace1;
        votingCardLayout.AddressSpace2 = voter.AddressSpace2;
        votingCardLayout.AddressSpace3 = voter.AddressSpace3;
        votingCardLayout.AddressSpace4 = voter.AddressSpace4;
        votingCardLayout.AddressSpace5 = voter.AddressSpace5;
        votingCardLayout.AddressSpace6 = voter.AddressSpace6;
        votingCardLayout.AddressSpace7 = voter.AddressSpace7;
        votingCardLayout.FrankingArea = voter.FrankingArea;
        votingCardLayout.AdditionalInformationValue = voter.VoterIdentification;
        votingCardLayout.VoterIdentification = voter.VoterIdentification;
        votingCardLayout.Authorizations = voter.Authorizations;

        votingCardLayout.FingerPrint = voter.FingerPrint.Replace(" ", "  ");
        votingCardLayout.EvotingWebSite = voter.EvotingWebSite;

        votingCardLayout.DomainsOfInfluence = voter.DomainsOfInfluence;

        if (voter.Metadata != null)
        {
            if (voter.Metadata.EvotingConfigFileName != null)
            {
                votingCardLayout.EvotingConfigFileName = voter.Metadata.EvotingConfigFileName;
            }
            votingCardLayout.NumberOfEnvelope = voter.Metadata.NumberOfEnvelope;
        }

        votingCardLayout.ReturnAddress = _electorMergerConfig.TextReturnAddress;
        votingCardLayout.Watermark = _electorMergerConfig.TextWatermark;

        votingCardLayout.TextLegalInformationDE = _electorMergerConfig.TextLegalInformationDE;
        votingCardLayout.TextLegalInformationFR = _electorMergerConfig.TextLegalInformationFR;
        votingCardLayout.TextLegalInformationIT = _electorMergerConfig.TextLegalInformationIT;
        votingCardLayout.TextLegalInformationRM = _electorMergerConfig.TextLegalInformationRM;

        votingCardLayout.TextChoiceReturnCodesDE = _electorMergerConfig.TextChoiceReturnCodesDE;
        votingCardLayout.TextChoiceReturnCodesFR = _electorMergerConfig.TextChoiceReturnCodesFR;
        votingCardLayout.TextChoiceReturnCodesIT = _electorMergerConfig.TextChoiceReturnCodesIT;
        votingCardLayout.TextChoiceReturnCodesRM = _electorMergerConfig.TextChoiceReturnCodesRM;

        votingCardLayout.FileImageDir = string.Format("{0}/", _directoryConfig.ImageDir.FopFilePath());

        votingCardLayout.ImageStartVotingKey = _imageMergerConfig.ImageStartVotingKey.FopPath();
        votingCardLayout.ImageBallotCastingKey = _imageMergerConfig.ImageBallotCastingKey.FopPath();
        votingCardLayout.ImageVoteCastReturnCode = _imageMergerConfig.ImageVoteCastReturnCode.FopPath();
        votingCardLayout.ImageChoiceReturnCode = _imageMergerConfig.ImageChoiceReturnCode.FopPath();

        votingCardLayout.ImageDatamatrixFileReturnMail = _imageMergerConfig.ImageDatamatrixFileReturnMail.FopPath();

        votingCardLayout.ContestDate = "";

        votingCardLayout.DateOfBirth = "" + voter.DateOfBirth;

        votingCardLayout.VoterAuthorization = voter.AuthorizationIdentification;

        return true;
    }

    public bool MergeMetadata(VotingCardLayout votingCardLayout, MetadataBo metadata)
    {
        Logger.Debug("Merge [Metadata : {0}]", metadata.EvotingConfigFileName);

        votingCardLayout.ImageCanton = _imageMergerConfig.ImageCanton.FopPath();
        votingCardLayout.ImageArrow = _imageMergerConfig.ImageArrow.FopPath();

        if (_imageMergerConfig.ImageDatamatrixFileReturnMail != null)
        {
            votingCardLayout.ImageDatamatrixFileReturnMail = _imageMergerConfig.ImageDatamatrixFileReturnMail.FopPath();
        }

        return true;
    }
}
