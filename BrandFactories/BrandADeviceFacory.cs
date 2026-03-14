namespace BrandFactories.AFactory;

public class BrandADeviceFactory : IDeviceFactory
{
    public Light CreateLight(string room)
    {
        return new Light(room, "Brand A Light");
    }

    public Thermostat CreateThermostat(string room)
    {
        return new Thermostat(room , "Brand A Thermostat");
    }

    public MotionSensor CreateSensor(string room)
    {
        return new MotionSensor(room, "Brand A Motion Sensor");
    }
}