// See https://aka.ms/new-console-template for more information

using System.Runtime.CompilerServices;
using Serwis;
bool isRunning = true;
UserManager userManager = new UserManager();
EquipmentManager equipmentManager = new EquipmentManager();
LeaseManager leaseManager = new LeaseManager();
Console.WriteLine("Welcome the mini version of LeaseMan!\nType 'help' for quick help.\n\n");
//quickHelp();
String uinput;
User? selectedUser = null;
Equipment? selectedEquipment = null;
while (isRunning)
{
    Console.Write("> ");
    uinput = Console.ReadLine();
    Console.WriteLine();
    String[] input = uinput.Split(' ');
    switch (input[0].ToLower())
    {
        case "help":
            quickHelp();
            break;
        case "add":
            if (input.Length < 2)            {
                Console.WriteLine("Invalid command format.\nAborted.");
                break;
            }
            add(input.Skip(1).ToArray());
            break;
        case "select":
            if (input.Length <= 1)            {
                Console.WriteLine("Invalid command format.\nAborted Select.");
            }
            select(input.Skip(1).ToArray());
            break;
        case "displayeq":
            if (input.Length < 3)            {
                Console.WriteLine("Invalid command format.\nAborted.");}
            else            {
                display(input.Skip(1).ToArray());
                }
            break;
        case "lease":
            if (input.Length < 2)            {
                Console.WriteLine("Invalid command format.\nAborted."); }
            else
            {
                lease(input.Skip(1).ToArray());
            }
            break;
        case "return":
            returnEq();
            break;
        case "exit":
            isRunning = false;
            break;
        case "displayselect":
            Console.WriteLine($"Selected user: {(selectedUser != null ? selectedUser.GetLogin() : "None")}");
            Console.WriteLine($"Selected equipment: {(selectedEquipment != null ? selectedEquipment.GetID().ToString() : "None")}");
            break;
        default:
            Console.WriteLine("Invalid command.\nType 'help' for quick help.");
            break;
    }
}
void add(String[] input)
{
    if(input[0].ToLower() == "user")
    {    
        userManager.AddUser(input.Skip(1).ToList());
    }
    else if(input[0].ToLower() == "equipment")
    {
        EquipmentType type;
        switch (input[1].ToLower())
        {
            case "laptop":
                type = EquipmentType.Laptop;
                break;
            case "projector":
                type = EquipmentType.Projector;
                break;
            case "camera":
                type = EquipmentType.Camera;
                break;
            default:
                Console.WriteLine("Invalid equipment type.\nAborted.");
                return;
        }
        equipmentManager.AddEquipment(type, input.Skip(2).ToList());
    }
    else
    {
        Console.WriteLine(input[1]);
    }
}
void select(String[] input)
{
    if(input[0].ToLower() == "user")
    {
        //Console.WriteLine("No such user found.\nAborted.");
        User user = userManager.GetUser(input[1]);
        if (user == null)
        {
            Console.WriteLine("No such user found.\nAborted.");
            return;
        }
        Console.WriteLine($"Selected user: {user.GetLogin()}");
        selectedUser = user;
    }
    else if(input[0].ToLower() == "equipment")
    {
        int id;
        try
        {
            id = Int32.Parse(input[1]);
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid equipment ID.\nAborted.");
            return;
        }
        Equipment equipment = equipmentManager.GetEquipment(id);
        if (equipment == null)
        {
            Console.WriteLine("No such equipment found.\nAborted.");
            return;
        }
        selectedEquipment = equipment;
        Console.WriteLine($"Selected equipment: {equipment.GetID()}");
    }
    else
    {
        Console.WriteLine("Invalid command format.\nAborted.");
    }
}
void display(String[] input)
{
    if (input[0].ToLower() == "eq")
    {
        int mode;
        switch (input[1].ToLower())
        {
            case "all":
                mode = 0;
                break;
            case "leas":
                mode = 1;
                break;
            case "noleas":
                mode = 2;
                break;
            default:
                Console.WriteLine("Invalid display mode.\nAborted.");
                return;
        }
        equipmentManager.DisplayEquipment(mode);
    }
    else
    {
        Console.WriteLine("Invalid command format.\nAborted.");
    }
}
void lease(String[] input)
{
    if (selectedUser == null || selectedEquipment == null)
    {
        Console.WriteLine("No user or equipment selected.\nAborted.");
        return;
    }
    int howLong;
    try
    {
        howLong = Int32.Parse(input[1]);
    }
    catch (FormatException)
    {
        Console.WriteLine("Invalid lease length.\nAborted.");
        return;
    }
    if (input.Length == 2)
    {
        leaseManager.AddLease(selectedUser, selectedEquipment, howLong);
    }
    else if (input.Length == 3)
    {
        String date = input[2];
        leaseManager.AddLease(selectedUser, selectedEquipment, howLong, date);
    }
    else
    {
        Console.WriteLine("Invalid command format.\nAborted.");
        return;
    }
}
void returnEq()
{
    if (selectedUser == null || selectedEquipment == null)
    {
        Console.WriteLine("No user or equipment selected.\nAborted.");
        return;
    }
    leaseManager.ReturnEquipment(selectedUser, selectedEquipment);
}
void quickHelp()
{
    Console.WriteLine("Available commands:");
    Console.WriteLine("help - displays this message");
    Console.WriteLine("add <user/equipment> <parameters> - adds a user or equipment to the system.");
    Console.WriteLine("USER parameters:\nlogin password user_type(Student/Employee) name surname");
    Console.WriteLine("EQUIPMENT parameters:\nequipment_type properties\nEach property has its own set of parameters.\n type 'help equipment <equipment_type>' for more details.");
    Console.WriteLine("select <user/equipment> <user_login/equipment_id> - selects a user or equipment.");
    Console.WriteLine("displayEQ <all/leas/noleas> - displays equipment based on lease status.");
    Console.WriteLine("lease lease_length [lease_date] - takes the selected user and eqipment and leases it.");
    Console.WriteLine("return - takes the selected user and eqipment and returns the item.");
}