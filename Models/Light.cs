using Models.Memo;
using Models.Memo;
using States.LightState;

namespace Models.LightModel;

public class Light : IStateAble
{
    public string Room { get; private set; }
    public IState State { get; private set; }

    public string Description { get; private set; }

    public Light(string room, string description)
    {
        Room = room;
        Description = description;
        State = new offState();
    }

    public void SetState(IState state)
    {
        State = state;
    }

    public DeviceMemento CreateMemento()
    {
        return new DeviceMemento(State);
    }

    public void Restore(DeviceMemento memento)
    {
        State = memento.savedLs_;
    }

    public string GetStatus()
    {
        return State.GetStatus();
    }
}