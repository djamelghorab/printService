using System.Text.RegularExpressions;

namespace Impression.Business.Utils.Ext;

public static class RegexExt
{
    public static int IntGroup(this Match match, string groupname)
    {
        string number = match.Groups.ContainsKey(groupname) ? match.Groups[groupname].Value : string.Empty;
        _ = int.TryParse(number, out int value);
        return value;
    }
}
