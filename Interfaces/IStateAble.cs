namespace Interfaces.Istateable;

public interface IStateAble
{
    public void SetState(IState state);

    public string GetStatus();
}