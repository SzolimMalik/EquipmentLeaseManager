namespace Serwis;  

public class EquipmentManager
{
    private List<Equipment> equipmentList = new List<Equipment>();
    public void AddEquipment(EquipmentType type, List<string> userPropertyList)
    {
        //Console.WriteLine("Adding new equipment...");
        equipmentList.Add(new Equipment(type, userPropertyList));
    }
    public List<Equipment> GetAllEquipment()
    {
        return equipmentList;
    }
    public void RemoveEquipment(Equipment equipment)
    {
        equipmentList.Remove(equipment);
    }
    public Equipment GetEquipment(int idNumber)
    {
        return equipmentList.Find(equipment => equipment.GetID() == idNumber);
    }
    public List<Equipment> DisplayEquipment()
    {
        return equipmentList;
    }
    public int MarkAsUnavailable(Equipment equipment)
    {
        if(equipment.IsAvailable())
        {
            equipment.ToggleAvailability();
            return 0;
        }
        return 1;
    }
    public int MarkAsAvailable(Equipment equipment)
    {
        if(!equipment.IsAvailable())
        {
            equipment.ToggleAvailability();
            return 0;
        }
        return 1;
    }
}