// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Business.Utils.Process;

public static class ArgumentListConverter
{
    public static string[] ToArgumentList(string arguments, string[] parameters = null)
    {
        if (string.IsNullOrWhiteSpace(arguments))
        {
            return [];
        }

        string[] argumentArray = arguments.Split(' ');

        if (parameters == null || parameters.Length == 0)
        {
            return argumentArray;
        }

        for (int i = 0; i < argumentArray.Length; i++)
        {
            argumentArray[i] = string.Format(argumentArray[i], parameters);
        }

        return argumentArray;
    }
}
