namespace Impression.CantonConfiguration.Interfaces;

public interface IEncryptionConfig
{
    string FileCryptorPath { get; }
    string EncryptionPassword { get; }
    string FileCryptorJavaOpts { get; }
    int NumberOfConcurrentProcesses { get; }
}