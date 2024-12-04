using Impression.Business.Supervisor;
using Impression.Engine;
using Impression.Engine.Data;
using System.Collections.Generic;

namespace Impression.App;

public interface IEngine
{
    Dictionary<ItemTypeEnum, ICommand> GetCommands();

    string ElecteurDir();

    ISupervisor GetSupervisor();
}
