// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Enums;

namespace Impression.Configuration.Interfaces;

public interface IApplicationConfig
{
    string BaseCantonConfiguration { get; }
    bool Debug { get; }
    bool IgnoreDependencyIntegrity { get; }
    string Log4NetConfig { get; }
    Canton Canton { get; }
    bool OpenDirectory { get; }
    int EngineNbWorker { get; }
    LanguageUi UiLang { get; }
    string MunicipalitiesXml { get; }
    public LayoutType LayoutType { get; }
}