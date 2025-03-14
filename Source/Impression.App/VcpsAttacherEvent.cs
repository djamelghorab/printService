// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.App;

public class VcpsAttacherEvent
{
    private static Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(VcpsAttacherEvent));

    public void AttachEvent(IVcpsApp vcpsApp)
    {
        vcpsApp.Progress += (id, fileState) =>
        {
            Logger.Info("Progress : {0} - {1}", id, fileState);
        };

        vcpsApp.Running += (applicationState) =>
        {
            Logger.Info("Total : {0}", applicationState);
        };
    }
}