using Impression.Encryption.Crypto.Interface;
using Impression.Encryption.Utils;
using Impression.Encryption.Utils.Interface;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Impression.Encryption.Crypto;

public class TextEncryptor
{
    private readonly ICryptoProvider _cryptoProvider;
    private readonly IHash _hash;

    public TextEncryptor(ICryptoProvider cryptoProvider,
        IHash hash)
    {
        _cryptoProvider = cryptoProvider;
        _hash = hash;
    }

    public byte[] Encrypt(string plainText, string password)
    {
        byte[] plainTextBytes = Encoding.UTF8.GetBytes(plainText);

        return Encrypt(plainTextBytes, password);
    }

    public byte[] Encrypt(byte[] plainText, string password)
    {
        byte[] salt = SaltGenerator.GenerateRandomSalt();
        //salt toujours de 512 bits (64 bytes) pour avoir un deriveBytes toujours
        //identique selon le mot de passe indépendamment du salt transmis en paramètre
        _hash.ComputeSha512(salt);

        using var ms = new MemoryStream();
        ms.Write(salt, 0, salt.Length);

        var encryptor = _cryptoProvider.ProvideEncryptor(password, salt);

        using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
        {
            cs.Write(plainText, 0, plainText.Length);
            cs.FlushFinalBlock();
        }

        return ms.ToArray();
    }

    public string Decrypt(byte[] cipherText, string password)
    {
        using var ms = new MemoryStream(cipherText);
        byte[] salt = new byte[64];
        ms.Read(salt, 0, salt.Length);

        var decryptor = _cryptoProvider.ProvideDecryptor(password, salt);

        using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
        using var sr = new StreamReader(cs, Encoding.UTF8);
        return sr.ReadToEnd();
    }
}
