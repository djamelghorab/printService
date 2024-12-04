using System;

namespace Impression.App;

public class ImpressionAttacherEvent
{
    private static Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ImpressionAttacherEvent));
    private readonly IServiceProvider _services;

    public ImpressionAttacherEvent(IServiceProvider services)
    {
        _services = services;
    }

    public void AttachEvent(IImpressionApp impressionApp)
    {

        impressionApp.Progress += (id, value) =>
        {
            Logger.Info("Progress : {0} - {1}", id, value);
        };

        impressionApp.Running += (value) =>
        {
            Logger.Info("Total : {0}", value);
        };
    }
}