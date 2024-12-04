using Impression.Business.Crypto.Encryption;
using Impression.Business.Utils;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace Impression.Business.Render;

public class XslTransformer
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(XslTransformer));

    private readonly Decryptor _decryptor;
    private readonly XmlResourceResolver _xmlResolver;

    public XslTransformer(Decryptor decryptor,
        XmlResourceResolver xmlResolver)
    {
        _decryptor = decryptor;
        _xmlResolver = xmlResolver;
    }

    public void Transform(string xml, string xsl, string xslPassword, string fo, Encoding foencoding)
    {
        Logger.Debug("Transform [Xml      : {0}]", xml);
        Logger.Debug("Transform [Xsl      : {0}]", xsl);
        Logger.Debug("Transform [Fo       : {0}]", fo);
        Logger.Debug("Transform [Encoding : {0}]", foencoding);

        var xmldoc = new XPathDocument(xml);
        var xsldoc = new XslCompiledTransform();

        using var stream = GetStream(xsl, xslPassword);
        using var reader = new StreamReader(stream);
        using var xmlReader = XmlReader.Create(reader);
        using var writer = new XmlTextWriter(fo, foencoding ?? Encoding.UTF8);
        xsldoc.Load(xmlReader, null, _xmlResolver);
        xsldoc.Transform(xmldoc, null, writer);
    }

    internal Stream GetStream(string xsl, string password)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // Les XSL sont fournies de deux manières différentes :
        //
        // 1. En mode debug, l'app.config contient le chemin vers les XSL
        //    sur le disque dur et les XSL sont en clair. Ca permet au développeur
        //    de ne pas recompiler l'application pour faire des modifications dans 
        //    les XSL. Les modifications sont immediatement prises en compte.
        //
        //     <add key="Impression.Xsl.Dir"    value="D:\Source\Impression.Business\XslClear" />
        //     <add key="Impression.XslXml"     value="{XslDir}\CarteVoteFribourg.xsl" />
        //     <add key="Impression.XslFo"      value="{XslDir}\CarteVoteFoFribourg.xsl" />
        //     <add key="Impression.Report.DeliveryNoteXsl"     value="{XslDir}\DeliveryNote.xsl" />
        //     <add key="Impression.Report.DeliveryNoteXslFo"   value="{XslDir}\DeliveryNoteFo.xsl" />
        //     <add key="Impression.Report.PrintedCardListXsl"     value="{XslDir}\PrintedCardList.xsl" />
        //     <add key="Impression.Report.PrintedCardListXslFo"   value="{XslDir}\PrintedCardListFo.xsl" />
        //
        // 2. En mode release, l'app.config ne contient pas les clés et les valeurs par defaut
        //    de la configuration du canton sont utilisées. Les fichiers XSL sont alors lus 
        //    des embedded ressources. Les embedded ressources sont cryptées et doivent être
        //    décryptés.
        //
        //    Les XSL cryptées se trouvent dans le dossier ..\Impression.Business\Xsl
        //    Les XSL cryptées sont copiées générées par le script ..\Impression.Business\XslClear\encrypt.bat
        //
        //     Impression.XslXml   : Impression.Business.Xsl.CarteVoteFribourg.xsl
        //     Impression.XslFo    : Impression.Business.Xsl.CarteVotefoFribourg.xsl
        //     Impression.Report.DeliveryNoteXsl   : Impression.Business.Xsl.DeliveryNoteFribourg.xsl
        //     Impression.Report.DeliveryNoteXslFo : Impression.Business.Xsl.DeliveryNoteFoFribourg.xsl
        //     Impression.Report.PrintedCardListXsl   : Impression.Business.Xsl.PrintedCardListFribourg.xsl
        //     Impression.Report.PrintedCardListXslFo : Impression.Business.Xsl.PrintedCardListFoFribourg.xsl

        var result = assembly.GetManifestResourceStream(xsl);
        if (result != null)
        {
            result = _decryptor.Decrypt(result, password);
        }

        if (result == null)
        {
            result = new FileStream(xsl, FileMode.Open, FileAccess.Read, FileShare.Read);
        }

        return result;
    }
}
