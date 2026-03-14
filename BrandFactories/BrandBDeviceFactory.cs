namespace BrandFactories.BFactory;

public class BrandBDeviceFactory : IDeviceFactory
{
    public Light CreateLight(string room)
    {
        return new Light(room, "Brand B Light");
    }

    public Thermostat CreateThermostat(string room)
    {
        return new Thermostat(room, "Brand B Thermostat");
    }

    public MotionSensor CreateSensor(string room)
    {
        return new MotionSensor(room, "Brand B Motion Sensor");
    }
}