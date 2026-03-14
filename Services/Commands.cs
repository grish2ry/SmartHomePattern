namespace Services.Commands;

public class TurnOnCommand : ICommand
{
    private Light light_;

    public TurnOnCommand(Light light)
    {
        light_ = light;
    }

    public void Execute()
    {
        light_.SetState(new onState());
    }

    public void Unexecute()
    {
        light_.SetState(new offState());
    }
}


public class TurnOffCommand : ICommand
{
    private Light light_;

    public TurnOffCommand(Light light)
    {
        light_ = light;
    }

    public void Execute()
    {
        light_.SetState(new offState());
    }

    public void Unexecute()
    {
        light_.SetState(new onState());
    }
}

public class SetTemperatureCommand : ICommand
{
    private Thermostat thermostat_;
    private IState state_;

    private DeviceMemento memento_;

    public SetTemperatureCommand(Thermostat thermostat, double temperature)
    {
        thermostat_ = thermostat;
        state_ = new TemperatureState(temperature);
    }

    public void Execute()
    {
        memento_ = thermostat_.CreateMemento();
        thermostat_.SetState(state_);
    }

    public void Unexecute()
    {
        thermostat_.Restore(memento_);
    }
}

public class SetMotionCommand : ICommand
{
    private MotionSensor sensor_;
    private IState state_;
    private DeviceMemento memento_;

    public SetMotionCommand(MotionSensor sensor)
    {
        sensor_ = sensor;
    }
    public void Execute()
    {
        memento_ = sensor_.CreateMemento();
        sensor_.SetState(new MotionTriggered());
    }

    public void Unexecute()
    {
        sensor_.Restore(memento_);
    }
}

public class OpenDoorCommand : ICommand
{
    private Door door_;
    private IState state_;
    private DeviceMemento memento_;

    public OpenDoorCommand(Door door)
    {
        door_ = door;
    }
    public void Execute()
    {
        memento_ = door_.CreateMemento();
        door_.Open();
    }

    public void Unexecute()
    {
        door_.Restore(memento_);
    }
}

public class CloseUnlockDoorCommand : ICommand
{
    private Door door_;
    private IState state_;
    private DeviceMemento memento_;

    public CloseUnlockDoorCommand(Door door)
    {
        door_ = door;
    }
    public void Execute()
    {
        memento_ = door_.CreateMemento();
        door_.SetState(new UnlockedClosedState());
    }

    public void Unexecute()
    {
        door_.Restore(memento_);
    }
}

public class LockDoorCommand : ICommand
{
    private Door door_;
    private IState state_;
    private DeviceMemento memento_;

    public LockDoorCommand(Door door)
    {
        door_ = door;
    }
    public void Execute()
    {
        memento_ = door_.CreateMemento();
        door_.SetState(new LockState());
    }

    public void Unexecute()
    {
        door_.Restore(memento_);
    }
}




