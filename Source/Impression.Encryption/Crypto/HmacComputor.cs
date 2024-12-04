using Impression.Encryption.Crypto.Interface;
using Impression.Encryption.Utils.Interface;
using System.IO;
using System.Linq;

namespace Impression.Encryption.Crypto;

public class HmacComputor : IHmacComputor
{
    private const int MAC_LENGTH = 64;
    private readonly IHash _hash;

    public HmacComputor(IHash hash)
    {
        _hash = hash;
    }

    public bool RemoveAndCompareMac(Stream data)
    {
        bool success = false;

        int delimitation = (int)(data.Length - MAC_LENGTH);
        byte[] writedMac = new byte[MAC_LENGTH];

        data.Position = delimitation;
        data.Read(writedMac, 0, MAC_LENGTH);

        data.SetLength(delimitation);

        byte[] computedMac = ComputeHmac(data);

        if (writedMac.SequenceEqual(computedMac))
        {
            success = true;
        }

        return success;
    }

    public bool AddMac(Stream data)
    {
        byte[] mac = ComputeHmac(data);
        data.Write(mac, 0, mac.Length);
        return true;
    }

    private byte[] ComputeHmac(Stream data)
    {
        data.Seek(0, SeekOrigin.Begin);
        return _hash.ComputeSha512(data);
    }
}
