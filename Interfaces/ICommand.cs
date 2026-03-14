namespace Interfaces.CommandInterface;

public interface ICommand
{
    public void Execute();

    public void Unexecute();
}