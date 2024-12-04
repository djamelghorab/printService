using System.IO;

namespace Impression.Encryption.Utils.Interface;

public interface IHash
{
    byte[] ComputeSha512(string plainText);
    byte[] ComputeSha512(byte[] plainText);
    byte[] ComputeSha512(Stream stream);
}