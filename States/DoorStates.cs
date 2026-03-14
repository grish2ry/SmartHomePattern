namespace States.Doorstates;

public class LockState : IState
{
    public string GetStatus() => $"locked";
    
}

public class UnlockedOpenedState : IState
{
    public string GetStatus() => $"Unlocked opened";
}

public class UnlockedClosedState : IState
{
    public string GetStatus() => $"Unlocked closed";
}




