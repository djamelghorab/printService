using Impression.Encryption.Crypto.Interface;
using Impression.Encryption.Utils;
using Impression.Encryption.Utils.Interface;
using System.IO;
using System.Security.Cryptography;

namespace Impression.Encryption.Crypto;

public class Encryptor : IEncryptor
{
    private readonly ICryptoProvider _cryptoProvider;
    private readonly IHash _hash;

    public Encryptor(ICryptoProvider cryptoProvider,
        IHash hash)
    {
        _cryptoProvider = cryptoProvider;
        _hash = hash;
    }

    public CryptoStream ProvideEncryptor(Stream cipheredData, string password, byte[] salt = null)
    {
        if (salt == null)
        {
            salt = SaltGenerator.GenerateRandomSalt();
        }
        //Lors du decrypt, il faut récupérer le salt dans les ciphered data.
        //On convient donc d'avoir un salt à taille fixe.
        //sha512 -> 512 bits (64 bytes) dans tous les cas.
        byte[] hashedSalt = _hash.ComputeSha512(salt);

        cipheredData.Write(hashedSalt, 0, hashedSalt.Length);

        var encryptor = _cryptoProvider.ProvideEncryptor(password, hashedSalt);
        return new CryptoStream(cipheredData, encryptor, CryptoStreamMode.Write);
    }

    public CryptoStream ProvideDecryptor(Stream cipheredData, string password)
    {
        byte[] salt = new byte[64];

        cipheredData.Seek(0, SeekOrigin.Begin);
        cipheredData.Read(salt, 0, salt.Length);

        var decryptor = _cryptoProvider.ProvideDecryptor(password, salt);
        return new CryptoStream(cipheredData, decryptor, CryptoStreamMode.Read);
    }
}