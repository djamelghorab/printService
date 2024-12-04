using Impression.Encryption;
using Impression.Encryption.Enum;
using Impression.Enums;
using System.IO;

namespace Impression.Business.Crypto.Encryption;

public class Decryptor
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(Decryptor));

    public Stream Decrypt(Stream cipheredData, string password)
    {
        if (cipheredData == null ||
            string.IsNullOrEmpty(password))
        {
            Logger.Error(ErrorEnum.DecryptorDecryptArgumentNull);
        }

        var decryptor = new AesEncryptor();
        var result = decryptor.TryDecrypt(cipheredData, password, out var state);

        if (state != StateProcessEnum.Success)
        {
            Logger.Error(ErrorEnum.DecryptorDecryptDecryptFailed);
        }

        return result;
    }
}
