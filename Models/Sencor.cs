using System.Reflection.Metadata.Ecma335;
using Models.Memo;

namespace Models.SensorModel;

public class MotionSensor : IStateAble
{
    private string room_;

    public IState State { get; private set; }

    public string Description { get; private set; }

    public MotionSensor(string room, string description)
    {
        room_ = room;
        Description = description;
        State = new MotionNotTriggered();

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
