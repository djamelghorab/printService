using Impression.Enums;

namespace Impression.CantonConfiguration.Interfaces;

public interface IApplicationConfig
{
    bool Debug { get; }
    string Log4NetConfig { get; }
    Canton Canton { get; }
    bool OpenDirectory { get; }
    int EngineNbWorker { get; }
    string EngineWatchDir { get; }
    LanguageUi UiLang { get; }
    string MunicipalitiesXml { get; }
}