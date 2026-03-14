namespace Services.Scheduler;

public class CommandScheduler
{
    private List<ICommand> commands_;

    public CommandScheduler()
    {
        commands_ = new List<ICommand>();
    }

    public void ScheduleCommand(ICommand command)
    {
        commands_.Add(command);
    }

    public void ExecuteCommands()
    {
        foreach (ICommand command in commands_)
        {
            command.Execute();
        }
    }
}