using Impression.Encryption.Crypto.Interface;
using Impression.Encryption.Utils.Interface;
using System.Security.Cryptography;

namespace Impression.Encryption.Crypto;

public class AesProvider : ICryptoProvider
{
    private readonly IHash _hash;
    private readonly IKeyDerivation _keyDerivation;

    public AesProvider(IHash hash,
        IKeyDerivation keyDerivation)
    {
        _hash = hash;
        _keyDerivation = keyDerivation;
    }

    public ICryptoTransform ProvideEncryptor(string password, byte[] salt)
    {
        return Provide(password, salt).CreateEncryptor();
    }

    public ICryptoTransform ProvideDecryptor(string password, byte[] salt)
    {
        return Provide(password, salt).CreateDecryptor();
    }

    private SymmetricAlgorithm Provide(string password, byte[] salt)
    {
        if (password == null)
        {
            password = string.Empty;
        }

        byte[] hashedPassword = _hash.ComputeSha512(password);
        var deriveBytes = _keyDerivation.DeriveBytes(hashedPassword, salt, 10, HashAlgorithmName.SHA1);

        var aes = Aes.Create();

        aes.BlockSize = 128;
        aes.KeySize = 256;
        //https://fr.wikipedia.org/wiki/Mode_d%27op%C3%A9ration_(cryptographie)
        aes.Mode = CipherMode.CFB;
        //https://asecuritysite.com/encryption/padding
        //https://fr.wikipedia.org/wiki/Remplissage_(cryptographie)
        aes.Padding = PaddingMode.PKCS7;

        aes.Key = deriveBytes.GetBytes(aes.KeySize / 8);
        //https://fr.wikipedia.org/wiki/Vecteur_d%27initialisation
        aes.IV = deriveBytes.GetBytes(aes.BlockSize / 8);

        return aes;
    }
}