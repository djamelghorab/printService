using Impression.Encryption.Utils.Interface;
using System.Security.Cryptography;

namespace Impression.Encryption.Utils;

public class KeyDerivation : IKeyDerivation
{
    public DeriveBytes DeriveBytes(byte[] data, byte[] salt, int iterations, HashAlgorithmName hashAlgorithmName)
    {
        return new Rfc2898DeriveBytes(data, salt, iterations, hashAlgorithmName);
    }
}