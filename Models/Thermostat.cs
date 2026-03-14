using System.ComponentModel;

namespace Models.ThermostatModel;

public class Thermostat : IStateAble
{
    public string Room { get; private set; }

    public IState State { get; private set; }

    public string Description { get; private set; }


    public  Thermostat(string room, string description)
    {
        Room = room;
        Description = description;
        State = new TemperatureState(0);

    }

    public DeviceMemento CreateMemento()
    {
        return new DeviceMemento(State);
    }

    public void Restore(DeviceMemento memento)
    {
        State = memento.savedLs_;
    }


    public void SetState(IState state)
    {
        State = state;
    }
    public string GetStatus()
    {
        return State.GetStatus();
    }
 


}