namespace States.LightState;

public class onState : IState
{
    public virtual string GetStatus()
    {
        return "On";
    }
}

public class offState : IState
{
    public string GetStatus()
    {
        return "Off";
    }
}

public class DimmedState : onState
{
    private double brightness_;
    public DimmedState(double brightness)
    {
        brightness_ = brightness;
    }
    public override string GetStatus()
    {
        return $"Brightness: {brightness_}";
    }
}

    