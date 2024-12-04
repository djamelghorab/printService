namespace Impression.Business.Configuration.Interfaces;

public interface IAxCryptConfig
{
    string EncryptionAxCryptPath { get; }
    string EncryptionAxCryptArgs { get; }
    string EncryptionPassword { get; }
}