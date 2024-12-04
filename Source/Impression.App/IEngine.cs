using Impression.Business.Supervisor;
using Impression.Engine;
using System;
using System.Collections.Generic;

namespace Impression.App;

public interface IEngine
{
    Dictionary<Type, ICommand> GetCommands();
    string GetContestDir();
    IStateSupervisor GetStateSupervisor();
}
