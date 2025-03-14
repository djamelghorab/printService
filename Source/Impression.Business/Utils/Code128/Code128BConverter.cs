// (c) Copyright 2025 Swiss Post Ltd.

using System.Linq;
using System.Text;

namespace Impression.Business.Utils.Code128;

/// <summary>
/// Références: https://fr.wikipedia.org/wiki/Code_128 , https://grandzebu.net/informatique/codbar/code128.htm#Version et https://github.com/mak3e/Barcode128 . 
/// Utiliser le tableau wikipedia pour les conversions.
/// </summary>
public class Code128BConverter
{

    private static readonly char STOP = (char)206;
    private static readonly char CODEC = (char)199;
    private static readonly char CODEB = (char)200;
    private static readonly char STARTB = (char)204;
    private static readonly char STARTC = (char)205;

    /// <summary>
    /// Tries to translate the input intstring into an output result in code128B.
    /// </summary>
    /// <param name="intString">the string to be translated to code128B.</param>
    /// <param name="result">the resulting translated string in code128B. Null if input was null or empty. Empty if input was invalid.</param>
    /// <returns>A boolean indicating whether intstring was valid or not.</returns>
    public bool TryConvertTo128B(string intString, out string result)
    {
        if (VerifyValidity(intString, out result))
        {
            Code128BType code;

            code = GetStartingCode(intString, out char startingChar);
            var translatedInput = new StringBuilder().Append(startingChar);
            TranslateStringToCode128B(code, intString, translatedInput);
            char checkSum = CheckSum(translatedInput);

            result = translatedInput.Append(checkSum).Append(STOP).ToString();

            return true;
        }
        else
        {
            return false;
        }
    }

    /// <summary>
    /// Translate a string in code128B, optimizing between code C and B, without the starting character, the checksum and the stop character.
    /// </summary>
    /// <param name="code">The starting code between Code.B and Code.C.</param>
    /// <param name="input">The string input to be translated to code128B.</param>
    /// <param name="translatedInput">the computed code128B translated string.</param>
    private static void TranslateStringToCode128B(Code128BType code, string input, StringBuilder translatedInput)
    {
        int index = 0;

        while (index < input.Length)
        {
            if (code == Code128BType.B)
            {
                if (CheckSwitchToC(input, index))
                {
                    translatedInput.Append(CODEC);
                    code = Code128BType.C;
                }
                else
                {
                    translatedInput.Append(input[index]);
                    index++;
                }
            }
            else
            {
                if (CheckSwitchToB(input, index))
                {
                    translatedInput.Append(CODEB);
                    code = Code128BType.B;
                }
                else
                {
                    int num = int.Parse(input.Substring(index, 2));
                    translatedInput.Append(Code128ToUniCode(num));
                    index += 2;
                }
            }
        }
    }

    private static bool VerifyValidity(string intString, out string result)
    {
        if (string.IsNullOrEmpty(intString))
        {
            result = null;
            return false;
        }
        bool isOnlyBasicLatin = intString.All(c => IsBasicLatin(c));
        result = isOnlyBasicLatin ? intString : null;
        return isOnlyBasicLatin;
    }

    private static bool IsBasicLatin(char character)
    {
        return character < 127 && character > 31;
    }

    private static Code128BType GetStartingCode(string input, out char startingChar)
    {
        if (CheckXRemainingNumbers(input, 0, 4))
        {
            startingChar = STARTC;
            return Code128BType.C;
        }
        startingChar = STARTB;
        return Code128BType.B;
    }

    /// <summary>
    /// Assume code B at the start, checks condition for optimization to code128B code C.
    /// </summary>
    /// <param name="input">The string to be translated from.</param>
    /// <param name="index">The current index of the translation.</param>
    /// <returns>A boolean indicating whether a switch to code C is adapted.</returns>
    private static bool CheckSwitchToC(string input, int index)
    {
        if (index + 4 == input.Length)
        {
            return CheckXRemainingNumbers(input, index, 4);
        }
        return CheckXRemainingNumbers(input, index, 6);
    }

    /// <summary>
    /// Assume code C at the start, checks condition for optimization to code128B code B.
    /// </summary>
    /// <param name="input">The string to be translated from.</param>
    /// <param name="index">The current index of the translation.</param>
    /// <returns>A boolean indicating whether a switch to code B is adapted.</returns>
    private static bool CheckSwitchToB(string input, int index)
    {
        return !CheckXRemainingNumbers(input, index, 2);
    }

    /// <summary>
    /// Checks whether there remains a certain number of characters and if they are digits from the index of the input string.
    /// </summary>
    /// <param name="input">The string to be checked.</param>
    /// <param name="index">The index from where the check starts.</param>
    /// <param name="check">The number of characters to be verified.</param>
    /// <returns>A boolean indicating whether there are X remaining numbers from current index.</returns>
    private static bool CheckXRemainingNumbers(string input, int index, int check)
    {
        int maxIndex = index + check - 1;

        if (maxIndex >= input.Length)
        {
            return false;
        }

        for (int i = maxIndex; i > index - 1; i--)
        {
            if (!char.IsDigit(input[i]))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Calculates the character representing the checksum of the starting character and the translated string with code128B rules.
    /// </summary>
    /// <param name="translatedInput">The translated code128B string</param>
    /// <returns>The character representing the code128B checksum.</returns>
    private static char CheckSum(StringBuilder translatedInput)
    {
        int checkSum = UniCodeToCode128(translatedInput[0]);
        for (int i = 1; i < translatedInput.Length; i++)
        {
            checkSum = (checkSum + UniCodeToCode128(translatedInput[i]) * (i)) % 103;
        }
        return Code128ToUniCode(checkSum);
    }

    private static char Code128ToUniCode(int value)
    {
        return value < 95 ? (char)(value + 32) : (char)(value + 100);
    }

    private static int UniCodeToCode128(int value)
    {
        return value < 127 ? value - 32 : value - 100;
    }
}
