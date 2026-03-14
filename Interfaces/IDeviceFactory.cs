namespace Interfaces.DeviceInterfaceFactory;

public interface IDeviceFactory
{
    public Light CreateLight(string room);
    public Thermostat CreateThermostat(string room);

    public MotionSensor CreateSensor(string room);


}