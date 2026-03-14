namespace Models.DoorModel;

public class Door : IStateAble
{
    public IState State { get; private set; }

    public string Description { get; private set; }

    public string Room {get; private set; }

    public Door(string room, string description)
    {
        Description = description;
        Room = room;
        State  = new UnlockedClosedState();

    }

    public void SetState(IState state)
    {
        State = state;
    }

    public DeviceMemento CreateMemento()
    {
        return  new DeviceMemento(State);
    }


    public void Restore(DeviceMemento memento)
    {
        State = memento.savedLs_;
    }

    public void Open()
    {
        State = (State is LockState)? State : new UnlockedOpenedState();
    }

    public void Close()
    {
        State = new UnlockedClosedState();
    }

    public string GetStatus()
    {
        return State.GetStatus(); 
    }
}