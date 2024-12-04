using System.Security.Cryptography;

namespace Impression.Encryption.Utils;

public class SaltGenerator
{
    public static byte[] GenerateRandomSalt()
    {
        return GenerateRandomSalt(64);
    }

    public static byte[] GenerateRandomSalt(int nbByte)
    {
        //8 is the minimum
        if (nbByte < 8)
        {
            nbByte = 8;
        }

        return RandomNumberGenerator.GetBytes(nbByte);
    }
}