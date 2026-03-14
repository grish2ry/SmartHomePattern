namespace States.TempState;

public class TemperatureState : IState
{
    public double Temperature { get; private set; }
    public TemperatureState(double temperature)
    {
        Temperature = temperature;
    }
    public string GetStatus()
    {
        return "Temperature: " + Temperature.ToString();
    }
}
