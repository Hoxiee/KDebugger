using NiDebugger.Core;

namespace NiDebugger.Commands
{
    public interface ICommands : IDebugService
    {
        bool Execute(string alias, string[] args = null);
        Command[] GetCommands();
    }
}