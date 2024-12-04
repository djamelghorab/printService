using Impression.Business.Configuration.Interfaces;
using Impression.Business.Utils.Process;
using Impression.Enums;

namespace Impression.Business.Crypto.Encryption;

public class AxCrypt
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(AxCrypt));

    private readonly ProcessManager _process;
    private readonly string _axCryptPath;
    private readonly string _axCryptArgs;
    private readonly string _axCryptPassword;
    private readonly object _lock = new();

    public AxCrypt(ProcessManager process, IAxCryptConfig config)
    {
        _process = process;
        _axCryptPath = config.EncryptionAxCryptPath;
        _axCryptArgs = config.EncryptionAxCryptArgs;
        _axCryptPassword = config.EncryptionPassword;
    }

    public ProcessRunResult Crypt(string fileOrDir)
    {
        string[] argumentValues = [_axCryptPassword, fileOrDir];

        // Le crypt est locké car nous avons constaté que le programme AxCrypt ne GARANTI PAS
        // que traitements simultanés soient effectués correctement.
        lock (_lock)
        {
            var result = _process.Run(
                (_, o) =>
                {
                    if (string.IsNullOrEmpty(o.Data))
                    {
                        return;
                    }
                    Logger.Debug("Crypt [{0}]", o.Data);
                },
                (_, o) =>
                {
                    if (string.IsNullOrEmpty(o.Data))
                    {
                        return;
                    }
                    Logger.Error(ErrorEnum.AxCryptCryptRunStdError, "Error [{0}]", o.Data);
                },
                _axCryptPath,
                _axCryptArgs,
                argumentValues
            );

            // 20161007 
            // Le axcrypt.exe tourne en background après le lancement
            // On arrete le resident process avec -x
            //
            // -x	eXit	End the resident server process, if loaded.
            _process.Run(
                (e, o) =>
                {
                    if (string.IsNullOrEmpty(o.Data))
                    {
                        return;
                    }
                    Logger.Debug("Crypt Exit [{0}]", o.Data);
                },
                (e, o) =>
                {
                    if (string.IsNullOrEmpty(o.Data))
                    {
                        return;
                    }
                    Logger.Error(ErrorEnum.AxCryptCryptExitStdError, "Error [{0}]", o.Data);
                },
                _axCryptPath,
                "-x"
            );

            return result;
        }
    }
}
