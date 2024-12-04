namespace Impression.Engine.Data;

public enum ItemTypeEnum
{
    Notify,

    ConfigurationGravityDir,
    ProcessInputConfiguration,
    EvotingContestVerified,
    InputEvotingPrintProcessed,
    InputConfigurationProcessed,
    InputContestProcessed,
    ProcessInputVoter,
    InputVoterProcessed,
    DataTransformed,
    LayoutProcessed,
    OutputFilesProcessed,
    AllInputVoterProcessed,


    ReportFinished,

    FileWatcher,
    WaitForever,
    StopProcessing,
    Init,

    EvotingPrintSigned,
    EvotingPrintVerified,
    EvotingConfigVerified,
}
