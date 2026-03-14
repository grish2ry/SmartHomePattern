namespace Models.Memo;

public class DeviceMemento
{
    public IState savedLs_ { get; private set; }

    public DeviceMemento(IState ls)
    {
        savedLs_ = ls;
    }
}