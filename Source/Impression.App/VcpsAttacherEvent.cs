// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Enums;

namespace Impression.App;

public class VcpsAttacherEvent
{
    private static Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(VcpsAttacherEvent));

    public void AttachEvents(IVcpsApp vcpsApp)
    {
        vcpsApp.Progress += ProgessEvent;
        vcpsApp.Running += RunningEvent;
    }

    public void DetachEvents(IVcpsApp vcpsApp)
    {
        vcpsApp.Progress -= ProgessEvent;
        vcpsApp.Running -= RunningEvent;
    }

    private void ProgessEvent(string id, FileState fileState)
    {
        Logger.Info("Progress : {0} - {1}", id, fileState);
    }

    private void RunningEvent(ApplicationState applicationState)
    {
        Logger.Info("Total : {0}", applicationState);
    }
}