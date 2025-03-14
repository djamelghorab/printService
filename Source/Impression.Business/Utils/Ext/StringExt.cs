// (c) Copyright 2025 Swiss Post Ltd.

using System;
using System.Linq;
using System.Text;

namespace Impression.Business.Utils.Ext;

public static class StringExt
{
    // Visual Studio utilise des \r\n à la place des \n trouvés dans
    // les fichiers PostScript générés pas Fop. Ici on répare le problème.
    public static string FixLineEnding(this string ugly)
    {
        return ugly.Replace("\r\n", "\n")
                   .Replace("\n\r", "\n");
    }

    public static string HexDump(this string expected)
    {
        if (expected == null)
        {
            return "<null>";
        }

        return expected.ToArray().HexDump();
    }

    public static string HexDump(this char[] bytes, int bytesPerLine = 16)
    {
        int bytesLength = bytes.Length;

        char[] HexChars = "0123456789ABCDEF".ToCharArray();

        int firstHexColumn =
              8                   // 8 characters for the address
            + 3;                  // 3 spaces

        int firstCharColumn = firstHexColumn
            + (bytesPerLine * 3)       // - 2 digit for the hexadecimal value and 1 space
            + ((bytesPerLine - 1) / 8) // - 1 extra space every 8 characters from the 9th
            + 2;                  // 2 spaces 

        int lineLength = firstCharColumn
            + bytesPerLine           // - characters to show the ascii value
            + Environment.NewLine.Length; // Carriage return and line feed (should normally be 2)

        char[] line = (new string(' ', lineLength - 2) + Environment.NewLine).ToCharArray();
        int expectedLines = (bytesLength + bytesPerLine - 1) / bytesPerLine;
        var result = new StringBuilder(expectedLines * lineLength);

        for (int i = 0; i < bytesLength; i += bytesPerLine)
        {
            line[0] = HexChars[(i >> 28) & 0xF];
            line[1] = HexChars[(i >> 24) & 0xF];
            line[2] = HexChars[(i >> 20) & 0xF];
            line[3] = HexChars[(i >> 16) & 0xF];
            line[4] = HexChars[(i >> 12) & 0xF];
            line[5] = HexChars[(i >> 8) & 0xF];
            line[6] = HexChars[(i >> 4) & 0xF];
            line[7] = HexChars[(i >> 0) & 0xF];

            int hexColumn = firstHexColumn;
            int charColumn = firstCharColumn;

            for (int j = 0; j < bytesPerLine; j++)
            {
                if (j > 0 && (j & 7) == 0)
                {
                    hexColumn++;
                }

                if (i + j >= bytesLength)
                {
                    line[hexColumn] = ' ';
                    line[hexColumn + 1] = ' ';
                    line[charColumn] = ' ';
                }
                else
                {
                    char b = bytes[i + j];
                    line[hexColumn] = HexChars[(b >> 4) & 0xF];
                    line[hexColumn + 1] = HexChars[b & 0xF];
                    line[charColumn] = b < 32 ? '·' : b;
                }
                hexColumn += 3;
                charColumn++;
            }
            _ = result.Append(line);
        }

        return result.ToString();
    }

    public static string FopPath(this string path)
    {
        return (string.Empty + path).Replace(@"\", @"/");
    }

    public static string FopFilePath(this string path)
    {
        return ("file:/" + path).Replace(@"\", @"/");
    }

    public static bool TryToEnum<T>(this string enumString, out T enumValue, bool ignoreCase = true)
    {
        enumValue = default;

        if (string.IsNullOrWhiteSpace(enumString))
        {
            return false;
        }

        if (!typeof(T).IsEnum)
        {
            return false;
        }

        foreach (T value in Enum.GetValues(typeof(T)))
        {
            string stringValue = value.ToString();
            if (ignoreCase)
            {
                enumString = enumString.ToLower();
                stringValue = stringValue.ToLower();
            }

            if (enumString == stringValue)
            {
                enumValue = value;
                return true;
            }
        }

        return false;
    }
}
