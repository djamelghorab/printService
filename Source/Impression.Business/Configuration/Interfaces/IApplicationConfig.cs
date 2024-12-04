using Impression.Enums;

namespace Impression.Business.Configuration.Interfaces;

public interface IApplicationConfig
{
    bool Debug { get; }
    CantonEnum Canton { get; }
    bool OpenDirectory { get; }
    string CantonPassword { get; }
    int EngineNbWorker { get; }
    string EngineWatchDir { get; }
    LangueUiEnum UiLang { get; }
    string CommunesXml { get; }
}