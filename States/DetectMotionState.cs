namespace States.MotionState;

public class MotionTriggered : IState
{
    public string GetStatus()
    {
        return "Motion Detected";
    }
}

public class MotionNotTriggered : IState
{
    public string GetStatus()
    {
        return "No Motion Detected";
    }
}