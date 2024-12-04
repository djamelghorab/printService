namespace Impression.Business.Utils.Process;

public static class ArgumentListConverter
{
    public static string[] ToArgumentList(string arguments, string[] parameters = null)
    {
        if (string.IsNullOrWhiteSpace(arguments))
        {
            return [];
        }

        string[] argumentList = arguments.Split(' ');

        if (parameters == null || parameters.Length == 0)
        {
            return argumentList;
        }

        for (int i = 0; i < argumentList.Length; i++)
        {
            argumentList[i] = string.Format(argumentList[i], parameters);
        }

        return argumentList;
    }
}
