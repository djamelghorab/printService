using Impression.Encryption.Crypto;
using Impression.Encryption.Enum;
using Impression.Encryption.Utils;
using System;
using System.IO;

namespace Impression.Encryption;

public class AesEncryptor
{
    private readonly AuthenticatedEncryptor _encryptor;

    public AesEncryptor()
    {
        var hash = new Hash();
        var keyDerivation = new KeyDerivation();
        var cryptoProvider = new AesProvider(hash, keyDerivation);
        var encryptor = new Encryptor(cryptoProvider, hash);
        var hmacComputor = new HmacComputor(hash);
        _encryptor = new AuthenticatedEncryptor(encryptor, hmacComputor);
    }

    public bool TryEncrypt(string clearFilePath, string cipherFilePath, string password)
    {
        if (!CheckFileExists(clearFilePath))
        {
            return false;
        }

        if (!CheckDirExists(cipherFilePath))
        {
            return false;
        }

        if (!CheckIsNotNull(password))
        {
            return false;
        }

        try
        {
            using var clearData = new FileStream(clearFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            using var cipheredData = new FileStream(cipherFilePath, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite);
            using var cs = _encryptor.TryEncrypt(clearData, cipheredData, password);
        }
        catch (Exception e)
        {
            Console.Error.WriteLine(e.Message);
            return false;
        }

        return true;
    }

    public StateProcessEnum Decrypt(string cipherFilePath, string clearFilePath, string password)
    {
        if (!CheckFileExists(cipherFilePath))
        {
            return StateProcessEnum.InvalidInput;
        }

        if (!CheckDirExists(clearFilePath))
        {
            return StateProcessEnum.InvalidInput;
        }

        if (!CheckIsNotNull(password))
        {
            return StateProcessEnum.InvalidInput;
        }

        var state = StateProcessEnum.Unknown;

        try
        {
            using var cipheredData = new FileStream(cipherFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            using var clearData = new FileStream(clearFilePath, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite);
            using var cs = _encryptor.TryDecrypt(cipheredData, clearData, password, out state);
        }
        catch (Exception e)
        {
            Console.Error.WriteLine(e.Message);
        }

        return state;
    }

    public Stream Encrypt(Stream plainData, string password, byte[] salt = null)
    {
        Stream result = new MemoryStream();

        try
        {
            using (plainData)
            {
                using var cipheredData = new MemoryStream();
                using var cs = _encryptor.TryEncrypt(plainData, cipheredData, password, salt);
                if (cs != null)
                {
                    cipheredData.Seek(0, SeekOrigin.Begin);
                    cipheredData.CopyTo(result);
                }
            }
        }
        catch (Exception e)
        {
            Console.Error.WriteLine(e.Message);
        }

        result.Seek(0, SeekOrigin.Begin);
        return result;
    }

    public Stream TryDecrypt(Stream cipheredData, string password, out StateProcessEnum state)
    {
        state = StateProcessEnum.Unknown;

        Stream result = new MemoryStream();

        try
        {
            using var plainData = new MemoryStream();
            using var cs = _encryptor.TryDecrypt(cipheredData, plainData, password, out state);
            if (state == StateProcessEnum.Success)
            {
                plainData.Seek(0, SeekOrigin.Begin);
                plainData.CopyTo(result);
            }
        }
        catch (Exception e)
        {
            Console.Error.WriteLine(e.Message);
        }

        result.Seek(0, SeekOrigin.Begin);
        return result;
    }

    private bool CheckIsNotNull(string value)
    {
        bool isNotNull = !string.IsNullOrEmpty(value);

        if (!isNotNull)
        {
            Console.Error.WriteLine("Null value detected, process stopped");
        }

        return isNotNull;
    }

    private bool CheckFileExists(string filePath)
    {
        if (!CheckIsNotNull(filePath))
        {
            return false;
        }

        bool exists = File.Exists(filePath);

        if (!exists)
        {
            string message = string.Format("The file does not exists : [{0}]", filePath);
            Console.Error.WriteLine(message);
        }

        return exists;
    }

    private bool CheckDirExists(string filePath)
    {
        if (!CheckIsNotNull(filePath))
        {
            return false;
        }

        string directory = Path.GetDirectoryName(filePath);
        bool exists = Directory.Exists(directory);

        if (!exists)
        {
            string message = string.Format("The directory [{0}] of the file [{1}]", directory, filePath);
            Console.Error.WriteLine(message);
        }

        return exists;
    }
}
