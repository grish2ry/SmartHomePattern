namespace Builders.AutomationBuilder;

public class AutomationRoutineBuilder
{
    public string Description { get; private set; }

    public AutomationRoutineBuilder AddTurnOnCommand(string device)
    {
        Description += $"Turn on {device}.\n";
        return this;
    }

    public AutomationRoutineBuilder AddSetTemperatureCommand(string device, int temperature)
    {
        Description += $"Set {temperature} for {device}.\n";
        return this;
    }

    public AutomationRoutineBuilder AddLockCommand(string device)
    {
        Description += $"Lock {device}.\n";
        return this;
    }

    public AutomationRoutineBuilder AddUnlockCommand(string device)
    {
        Description += $"Unlock {device}.\n";
        return this;
    }

    public AutomationRoutineBuilder AddWaitCommand(int seconds)
    {
        Description += $"Wait for {seconds} seconds.\n";
        return this;
    }

    public AutomationRoutine Build()
    {
        return new AutomationRoutine(Description);
    }



}