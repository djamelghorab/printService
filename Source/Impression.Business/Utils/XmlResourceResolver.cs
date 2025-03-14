// (c) Copyright 2025 Swiss Post Ltd.

using Impression.CantonConfiguration.Interfaces;
using System;
using System.IO;
using System.Reflection;
using System.Xml;

namespace Impression.Business.Utils;

public class XmlResourceResolver : XmlResolver
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(XmlResourceResolver));
    private readonly string _xslWidgetDir;

    public XmlResourceResolver(IDirectoryConfig directoryConfig)
    {
        _xslWidgetDir = directoryConfig.XslWidgetDir;
    }

    /// <summary>
    /// Retrieve XSL widgets that are included in XSL layouts
    /// </summary>
    /// <param name="absoluteUri">For example "res://CoverPage.xsl"</param>
    /// <param name="role"></param>
    /// <param name="ofObjectToReturn"></param>
    /// <returns></returns>
    public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
    {
        var widgetPath = GetWidgetPath(absoluteUri);
        Logger.Info("Attempting to retrieve: {0}", widgetPath);

        if (File.Exists(widgetPath))
        {
            return new FileStream(widgetPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        }
        else
        {
            return null;
        }
    }

    internal string GetWidgetPath(Uri absoluteUri)
    {
        string widgetFileName = absoluteUri?.OriginalString?.Replace("res://", "");
        return Path.Combine(_xslWidgetDir, widgetFileName);
    }
}