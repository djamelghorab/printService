using System;
using System.IO;
using System.Reflection;
using System.Xml;

namespace Impression.Business.Utils;

public class XmlResourceResolver : XmlResolver
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(XmlResourceResolver));

    public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
    {
        Stream result = null;

        string sUri = absoluteUri.OriginalString;

        string assemblyName = GetAssemblyName(sUri);
        string fileName = GetFileName(sUri);
        string embeddedResourceName = string.Format("{0}.{1}", assemblyName, fileName);

        Logger.Info("Attempting to retrieve: {0}", absoluteUri);

        if (absoluteUri.Scheme == "res")
        {
            try
            {
                Assembly assembly;

                if (assemblyName == "Impression.Business")
                {
                    assembly = Assembly.GetAssembly(typeof(XmlResourceResolver));
                }
                else
                {
                    return null;
                }

                result = assembly.GetManifestResourceStream(embeddedResourceName);
            }
            catch (Exception exception)
            {
                Logger.Debug(exception.Message);
                throw;
            }
        }

        return result;
    }

    internal string GetAssemblyName(string uri)
    {
        string result = string.Empty;

        if (string.IsNullOrEmpty(uri))
        {
            return result;
        }

        int start = uri.LastIndexOf("//") + 2;
        int end = uri.LastIndexOf('?');
        int length = end - start;

        result = uri.Substring(start, length);

        return result;
    }

    internal string GetFileName(string uri)
    {
        string result = string.Empty;

        if (string.IsNullOrEmpty(uri))
        {
            return result;
        }

        int start = uri.LastIndexOf('?') + 1;

        result = uri.Substring(start);

        return result;
    }
}