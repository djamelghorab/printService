using System.IO;
using System.Security.Cryptography;

namespace Impression.Encryption.Crypto.Interface;

public interface IEncryptor
{
    CryptoStream ProvideEncryptor(Stream cipheredData, string password, byte[] salt = null);
    CryptoStream ProvideDecryptor(Stream cipheredData, string password);
}