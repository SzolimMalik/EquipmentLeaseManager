namespace Serwis;  

public class EquipmentManager
{
    private List<Equipment> equipmentList = new List<Equipment>();
    public void AddEquipment(EquipmentType type, List<string> userPropertyList)
    {
        Equipment newEquipment = new Equipment(type, userPropertyList);
        equipmentList.Add(newEquipment);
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
    public void DisplayEquipment(int mode)
    {
        List<Equipment> filteredEquipmentList = new List<Equipment>(equipmentList);
        switch (mode)
        {
            case 1:
                filteredEquipmentList = equipmentList.FindAll(equipment => equipment.IsAvailable() == true);
                break;
            case 2:
                filteredEquipmentList = equipmentList.FindAll(equipment => equipment.IsAvailable() == false);
                break;
            default:
                //Console.WriteLine("");
                break;
        }
        if (filteredEquipmentList.Count == 0)
        {
            Console.WriteLine("No equipment found");
            return;
        }
        foreach(Equipment equipment in filteredEquipmentList)
        { 
            Console.WriteLine($"Equipment ID: {equipment.GetID()}\nProperties:");
            foreach(string prop in equipment.GetPropertyList())
            {
                Console.WriteLine($"{prop}: {equipment.GetProperty(prop)}");
            }
            Console.WriteLine($"Available: {equipment.IsAvailable()}");
            Console.WriteLine("-----------------------------");
        }
    }
    public void markAsUnavailable(Equipment equipment)
    {
        equipment.ToggleAvailability();
    }
}