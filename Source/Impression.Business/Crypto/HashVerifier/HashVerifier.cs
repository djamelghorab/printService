// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Enums;
using Impression.Generated.HashVerifierInput;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Serialization;

namespace Impression.Business.Crypto.HashVerifier;

/// <summary>
/// Le programme vérifie les valeurs de hachage des third parties (GhostScript, Apache FOP, ...)
/// utilisées lors de la génération des cartes de votes.
/// </summary>
public class HashVerifier
{
    private readonly string _baseDirectory;
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(HashVerifier));

    public static string DefaultInputEmbeddedRessource { get; private set; } = "Impression.Business.Crypto.HashVerifier.HashVerifierInput.xml";

    public HashVerifier(string baseDirectory)
    {
        _baseDirectory = baseDirectory;
    }

    public HashVerifierInput ReadInputFromEmbeddedRessource(string embeddedRessource, Assembly executingAssembly = null)
    {
        var assembly = executingAssembly ?? Assembly.GetExecutingAssembly();
        var embeddedRessourceStream = assembly.GetManifestResourceStream(embeddedRessource);

        var xmlSerializer = new XmlSerializer(typeof(HashVerifierInput));
        return (HashVerifierInput)xmlSerializer.Deserialize(embeddedRessourceStream);
    }

    public bool VerifyDependencyHashes(HashVerifierInput hashVerifierInput)
    {
        var results = new List<bool>(hashVerifierInput.HashFile.Length);

        foreach (var hashFile in hashVerifierInput.HashFile)
        {
            bool result = VerifyHash(hashFile);
            results.Add(result);

            if (!result)
            {
                Logger.Error(
                    Error.HashVerifierDependencyHasNotBeenVerified,
                    "The integrity of dependency [{0}] could not be verified. The dependency does not match the {1} value [{2}].",
                    hashFile.RelativeFilePath,
                    hashFile.HashAlgorithm.ToString(),
                    hashFile.ExpectedHash
                );
            }
        }

        bool success = results.TrueForAll(x => x);
        Logger.Info("VerifyDependencyHashes - Success [{0}]", success);

        return success;
    }

    private bool VerifyHash(HashFile hashFile)
    {
        string absoluteFilePath = GetAbsoluteFilePath(hashFile);

        using var hashAlgorithm = GetHashAlgorithm(hashFile);
        using var stream = File.Open(absoluteFilePath, FileMode.Open, FileAccess.Read);

        stream.Position = 0;

        byte[] hashBytes = hashAlgorithm.ComputeHash(stream);
        string hashHex = ToHex(hashBytes);

        return StringComparer.OrdinalIgnoreCase.Compare(hashFile.ExpectedHash, hashHex) == 0;
    }

    private System.Security.Cryptography.HashAlgorithm GetHashAlgorithm(HashFile hashFile)
    {
        return hashFile.HashAlgorithm switch
        {
            Generated.HashVerifierInput.HashAlgorithm.SHA256 => SHA256.Create(),
            Generated.HashVerifierInput.HashAlgorithm.SHA512 => SHA512.Create(),
            _ => SHA256.Create(),
        };
    }

    private string GetAbsoluteFilePath(HashFile hashFile)
    {
        return @$"{_baseDirectory}\{hashFile.RelativeFilePath}";
    }

    private static string ToHex(byte[] bytes)
    {
        var stringBuilder = new StringBuilder();

        for (int i = 0; i < bytes.Length; i++)
        {
            stringBuilder.Append(bytes[i].ToString("x2"));
        }

        return stringBuilder.ToString();
    }
}
