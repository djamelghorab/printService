using System.Security.Cryptography;

namespace Impression.Encryption.Crypto.Interface;

public interface ICryptoProvider
{
    ICryptoTransform ProvideEncryptor(string password, byte[] salt);
    ICryptoTransform ProvideDecryptor(string password, byte[] salt);
}