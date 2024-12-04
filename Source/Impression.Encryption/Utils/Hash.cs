using Impression.Encryption.Utils.Interface;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Impression.Encryption.Utils;

public class Hash : IHash
{
    public byte[] ComputeSha512(string plainText)
    {
        byte[] plainTextBytes = Encoding.UTF8.GetBytes(plainText);
        return ComputeSha512(plainTextBytes);
    }

    public byte[] ComputeSha512(byte[] plainText)
    {
        return SHA512.Create().ComputeHash(plainText);
    }

    public byte[] ComputeSha512(Stream stream)
    {
        return SHA512.Create().ComputeHash(stream);
    }
}