// (c) Copyright 2025 Swiss Post Ltd.

using System.Text.RegularExpressions;

namespace Impression.Business.Utils.Ext;

public static class RegexExt
{
    public static int IntGroup(this Match match, string groupName)
    {
        string number = match.Groups.ContainsKey(groupName) ? match.Groups[groupName].Value : string.Empty;
        _ = int.TryParse(number, out int value);
        return value;
    }
}
