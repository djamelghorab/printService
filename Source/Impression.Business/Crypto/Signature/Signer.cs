// (c) Copyright 2025 Swiss Post Ltd.

using Impression.CantonConfiguration.Interfaces;
using Impression.Contract;
using Impression.Enums;
using Org.BouncyCastle.Cms;
using Org.BouncyCastle.Pkcs;
using System.IO;
using System.Security.Cryptography;

namespace Impression.Business.Crypto.Signature;

public class Signer
{
    private readonly string _keyStore;
    private readonly string _keyStorePassword;
    private readonly string _keyName;

    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(Signer));

    public Signer(ISignatureConfig signatureConfig)
    {
        _keyStore = signatureConfig.SignatureKeyStore;
        _keyStorePassword = signatureConfig.SignatureKeyStorePassword;
        _keyName = signatureConfig.SignatureSignKeyName;
    }

    public void Sign(
        string pathDataToSign,
        string pathSignature)
    {
        CheckAllFilesExist(_keyStore,
            pathDataToSign);

        SignFile(pathDataToSign, pathSignature, _keyStore, _keyStorePassword, _keyName);
    }

    private void CheckAllFilesExist(params string[] paths)
    {
        bool allFilesExist = true;

        foreach (string path in paths)
        {
            if (!File.Exists(path))
            {
                allFilesExist = false;

                Logger.Error(Error.SignerFileNotExists,
                    "Path : [{0}]",
                    path);
            }
        }

        Ensure.IsTrue(allFilesExist, Error.SignerFileNotExists);
    }
    private void SignFile(
        string pathDataToSign,
        string pathSignature,
        string pathKeyStore,
        string pathKeyStorePassword,
        string keyName)
    {
        using var dataToSignStream = new FileStream(pathDataToSign, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var signatureFileStream = new FileStream(pathSignature, FileMode.OpenOrCreate, FileAccess.Write);
        using var keyStoreStream = new FileStream(pathKeyStore, FileMode.Open, FileAccess.Read);
        string password = File.ReadAllText(pathKeyStorePassword);

        SignStream(dataToSignStream, signatureFileStream, keyStoreStream, password, keyName);
    }

    internal void SignStream(
        Stream dataToSign,
        Stream signature,
        Stream keyStore,
        string password,
        string keyName)
    {
        var pkcs12Store = new Pkcs12StoreBuilder().Build();
        pkcs12Store.Load(keyStore, password.ToCharArray());

        var privateKey = pkcs12Store.GetKey(keyName);
        var certificate = pkcs12Store.GetCertificate(keyName);

        var sha256 = Oid.FromFriendlyName("SHA256", OidGroup.HashAlgorithm);
        var rsassapss = Oid.FromFriendlyName("RSASSA-PSS", OidGroup.SignatureAlgorithm);

        var cmsSignedData = new CmsSignedDataStreamGenerator();
        cmsSignedData.AddSigner(privateKey.Key, certificate.Certificate, rsassapss.Value, sha256.Value);

        using var signerStream = cmsSignedData.Open(signature, encapsulate: false);
        dataToSign.CopyTo(signerStream);
    }
}
