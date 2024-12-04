using System;
using System.Linq;

namespace Impression.Encryption.Utils;

public static class Encoder
{
    public static string Encode(this byte[] data)
    {
        return BitConverter.ToString(data)
            .Replace("-", string.Empty);
    }

    public static byte[] Decode(this string encodedData)
    {
        return Enumerable.Range(0, encodedData.Length)
                         .Where(x => x % 2 == 0)
                         .Select(x => Convert.ToByte(encodedData.Substring(x, 2), 16))
                         .ToArray();
    }
}