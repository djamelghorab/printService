using Impression.Encryption.Crypto.Interface;
using Impression.Encryption.Enum;
using System.IO;
using System.Security.Cryptography;

namespace Impression.Encryption.Crypto;

public class AuthenticatedEncryptor : IAuthenticatedEncryptor
{
    private readonly IEncryptor _encryptor;
    private readonly IHmacComputor _hmacComputor;

    public AuthenticatedEncryptor(IEncryptor encryptor,
        IHmacComputor hmacComputor)
    {
        _encryptor = encryptor;
        _hmacComputor = hmacComputor;
    }

    public CryptoStream TryEncrypt(Stream plainData, Stream cipheredData, string password, byte[] salt = null)
    {
        Stream copiedPlainData = new MemoryStream();

        plainData.CopyTo(copiedPlainData);
        _hmacComputor.AddMac(copiedPlainData);

        copiedPlainData.Seek(0, SeekOrigin.Begin);
        cipheredData.Seek(0, SeekOrigin.Begin);

        var cs = _encryptor.ProvideEncryptor(cipheredData, password, salt);

        copiedPlainData.CopyTo(cs);
        cs.FlushFinalBlock();
        _hmacComputor.AddMac(cipheredData);

        return cs;
    }

    public CryptoStream TryDecrypt(Stream cipheredData, Stream plainData, string password, out StateProcessEnum state)
    {
        Stream copiedCipheredData = new MemoryStream();

        cipheredData.CopyTo(copiedCipheredData);

        bool success = _hmacComputor.RemoveAndCompareMac(copiedCipheredData);

        if (!success)
        {
            state = StateProcessEnum.CorruptedFile;
            return null;
        }

        copiedCipheredData.Seek(0, SeekOrigin.Begin);
        plainData.Seek(0, SeekOrigin.Begin);

        CryptoStream cs;
        try
        {
            cs = _encryptor.ProvideDecryptor(copiedCipheredData, password);

            cs.CopyTo(plainData);
        }
        catch
        {
            state = StateProcessEnum.InvalidPassword;
            return null;
        }

        success = _hmacComputor.RemoveAndCompareMac(plainData);

        if (!success)
        {
            state = StateProcessEnum.InvalidPassword;
            return null;
        }

        state = StateProcessEnum.Success;
        return cs;
    }
}