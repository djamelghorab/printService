using System.IO;

namespace Impression.Encryption.Crypto.Interface;

public interface IHmacComputor
{
    bool RemoveAndCompareMac(Stream data);
    bool AddMac(Stream data);
}
