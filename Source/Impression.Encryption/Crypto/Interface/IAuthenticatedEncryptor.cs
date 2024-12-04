using Impression.Encryption.Enum;
using System.IO;
using System.Security.Cryptography;

namespace Impression.Encryption.Crypto.Interface;

public interface IAuthenticatedEncryptor
{
    CryptoStream TryEncrypt(Stream plainData, Stream cipheredData, string password, byte[] salt = null);
    CryptoStream TryDecrypt(Stream cipheredData, Stream plainData, string password, out StateProcessEnum state);
}