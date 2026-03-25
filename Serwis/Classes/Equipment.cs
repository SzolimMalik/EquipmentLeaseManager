namespace Serwis;

public enum EquipmentType
{
    Laptop,
    Projector,
    Camera
}
public class Equipment
{
    private static int globalID = 0;
    private int localId;
    private string name;
    private Dictionary<string, string> properties = new Dictionary<string, string>();
    private List<string> propertyList = new List<string>{"make", "model", "year"};
    private EquipmentType type;
    private bool available = true;
    public Equipment(EquipmentType type, List<string> userPropertyList)
    {
        this.type = type;
        this.localId = globalID++;
        switch (type)
        {
            case EquipmentType.Laptop:
                this.name = "Laptop";
                propertyList.AddRange("CPU", "GPU");
                break;
            case EquipmentType.Projector:
                this.name = "Projector";
                propertyList.AddRange("Brightness", "Lamp lifetime");
                break;
            case EquipmentType.Camera:
                this.name = "Camera";
                propertyList.AddRange("Lens model", "Max resolution");
                break;
            default:
                this.name = "Unknown";
                break;
        }

        if (propertyList.Count != userPropertyList.Count)
        {
            throw new Exception("Invalid number of properties");
        }

        for (int i = 0; i < propertyList.Count; i++)
        {
            properties.Add(propertyList[i], userPropertyList[i]);
        }
    }
    public string GetProperty(string propName)
    {
        return properties[propName];
    }
    public List<string> GetPropertyList()
    {
        return propertyList;
    }
    public int GetID()
    {
        return localId;
    }
    public bool IsAvailable()
    {
        return available;
    }
    public void ToggleAvailability()
    {
        available = !available;
    }
}