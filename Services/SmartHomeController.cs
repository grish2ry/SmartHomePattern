

namespace Services.SmartHomeControllerService;

public class SmartHomeController
{
    private Dictionary<string, IStateAble> devices_;
    private static SmartHomeController instance_;
    private SmartHomeController()
    {
        devices_ = new Dictionary<string, IStateAble>();
    }

    public static SmartHomeController Instance
    {
        get 
        {
            if (instance_ == null)
            {
                instance_ = new SmartHomeController();
            }
            return instance_;
        }
        
    }

    public void RegisterDevice(IStateAble device, string name)
    {
        devices_.Add(name, device);
    }

    public void UnregisterDevice(IStateAble device)
    {
        var key = devices_.FirstOrDefault(d => d.Value == device).Key;
        if(key != null)
            devices_.Remove(key);
    }


    public void SetState(string name, IState state)
    {

        if(devices_[name] != null)
        {
            devices_[name].SetState(state);
        }
    }
    
    public string GetStatus(string name)
    {
        return devices_[name]?.GetStatus() ?? $"No device with name {name}";
    }
        

}





    
