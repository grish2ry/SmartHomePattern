using System.Security.AccessControl;

namespace Services.Composite.MacroComs;

public class MacroCommand : ICommand
{
    private List<ICommand> commands_ ;

    public MacroCommand()
    {
        commands_ = new List<ICommand>();
    }

    public void AddCommand(ICommand command)
    {
        commands_.Add(command);
    }

    public void Execute()
    {
        foreach(var coms in commands_)
        {
            coms.Execute();
        }
    }
    public void Unexecute()
    {
        foreach(var coms in commands_)
        {
            coms.Unexecute();
        }
    }

}