using System.Security.Cryptography;

namespace Impression.Encryption.Utils.Interface;

public interface IKeyDerivation
{
    DeriveBytes DeriveBytes(byte[] data, byte[] salt, int iterations, HashAlgorithmName hashAlgorithmName);
}