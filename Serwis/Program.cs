// See https://aka.ms/new-console-template for more information

using System.Runtime.CompilerServices;
using Serwis;
bool isRunning = true;
UserManager userManager = new UserManager();
EquipmentManager equipmentManager = new EquipmentManager();
LeaseManager leaseManager = new LeaseManager();
Console.WriteLine("Welcome the mini version of LeaseMan!\nType 'help' for quick help.\n");
//quickHelp();
String uinput;
User? selectedUser = null;
Equipment? selectedEquipment = null;
while (isRunning)
{
    Console.Write("> ");
    uinput = Console.ReadLine();
    //Console.WriteLine();
    String[] input = uinput.Split(' ');
    switch (input[0].ToLower())
    {
        case "help":
            if (input.Length > 1)
            {
                quickHelp(input[1]);
            }
            else
            {
                quickHelp();
            }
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
        case "display":
            if (input.Length < 2)            {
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
        case "forceq":
            switch (input[1].ToLower())
            {
                case "unavail":
                    int code = equipmentManager.MarkAsUnavailable(selectedEquipment);
                    switch (code)
                    {
                        case 0:
                            Console.WriteLine("Equipment marked as unavailable.");
                            break;
                        case 1:
                            Console.WriteLine("Equipment is already unavailable.");
                            break;
                    }
                    break;
                case "avail":
                    int code2 = equipmentManager.MarkAsAvailable(selectedEquipment);
                    switch (code2)
                    {
                        case 0:
                            Console.WriteLine("Equipment marked as available.");
                            break;
                        case 1:
                            Console.WriteLine("Equipment is already available.");
                            break;
                    }
                    break;
            }
            break;
        case "report":
            doMiniReport();
            break;
        default:
            Console.WriteLine("Invalid command.\nType 'help' for quick help.");
            break;
    }
}
void add(String[] input)
{
    switch (input[0].ToLower())
    {
        case "user":
            userManager.AddUser(input.Skip(1).ToList());
            break;
        case "equipment":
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
            break;
        
        default:
            Console.WriteLine("Invalid command format.\nAborted.");
            break;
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
    else if(input[0].ToLower() == "clear")
    {
        selectedUser = null;
        selectedEquipment = null;
        Console.WriteLine("Selection cleared.");
    }
    else
    {
        Console.WriteLine("Invalid command format.\nAborted.");
    }
}
void display(String[] input)
{
    switch (input[0].ToLower())
    {
        case "lease":
            if(input.Length < 2)            {
                Console.WriteLine("Invalid command format.\nAborted.");
                return;
            }
            int mode;
            switch (input[1].ToLower())
            {
                case "ontime":
                    mode = 0;
                    break;
                case "overdue":
                    mode = 1;
                    break;
                case "noret":
                    mode = 2;
                    break;
                default:
                    Console.WriteLine("Invalid command argument.\nAborted.");
                    return;
            }
            List<Lease> filteredLeases = leaseManager.DisplayeLeases(mode, null);
            if (filteredLeases.Count == 0)
            {
                Console.WriteLine("No leases found");
                break;
            }
            foreach(Lease lease in filteredLeases)
            {
                Console.WriteLine($"Leaser: {lease.GetLeaser().GetLogin()}\nEquipment ID: {lease.GetLeasedEquipment().GetID()}\nLease date: {lease.GetLeaseDate()}\nReturn date: {lease.GetReturnDate()}\nOn time: {lease.GetIsOnTime()}");
                Console.WriteLine("-----------------------------");
            }
            break;
        case "ulease":
            if(selectedUser == null)            {
                Console.WriteLine("No user selected.\nAborted.");
                break;
            }
            List<Lease> filteredLeases2 = leaseManager.DisplayeLeases(0, selectedUser);
            if (filteredLeases2.Count == 0)
            {
                Console.WriteLine("No leases found");
                break;
            }
            foreach(Lease lease in filteredLeases2)
            {
                Console.WriteLine($"Leaser: {lease.GetLeaser().GetLogin()}\nEquipment ID: {lease.GetLeasedEquipment().GetID()}\nLease date: {lease.GetLeaseDate()}\nReturn date: {lease.GetReturnDate()}\nOn time: {lease.GetIsOnTime()}");
                Console.WriteLine("-----------------------------");
            }
            break;
        case "eq":
            int count = 0;
            foreach(Equipment equipment in equipmentManager.DisplayEquipment())
            {
                if(input.Length == 2 && ((input[1].ToLower()== "avail" && !equipment.IsAvailable()) || (input[1].ToLower()== "unavail" && equipment.IsAvailable()) ))
                {
                    continue;
                }
                count++;
                Console.WriteLine($"Equipment ID: {equipment.GetID()}\nProperties:");
                foreach(string prop in equipment.GetPropertyList())
                {
                    Console.WriteLine($"{prop}: {equipment.GetProperty(prop)}");

                }
                Console.WriteLine($"Available: {equipment.IsAvailable()}");
                Console.WriteLine("-----------------------------");
            }
            if(count == 0)
            {
                Console.WriteLine("No equipment found.");
            }
            //equipmentManager.DisplayEquipment();
            break;
        case "user":
            foreach(User user in userManager.GetAllUsers())
            {
                Console.WriteLine($"Login: {user.GetLogin()}\nName: {user.GetName()} {user.GetSurname()}\nUser type: {user.GetUserType()}");
                Console.WriteLine("-----------------------------");
            }
            break;
        
        default:
            Console.WriteLine("Invalid display mode.\nAborted.");
            return;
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
        howLong = Int32.Parse(input[0]);
    }
    catch (FormatException)
    {
        Console.WriteLine("Invalid lease length.\nAborted.");
        return;
    }
    if (input.Length == 1)
    {
        leaseManager.AddLease(selectedUser, selectedEquipment, howLong);
    }
    else if (input.Length == 2)
    {
        String date = input[1];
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
void quickHelp(String? topic = null)
{
    if(topic != null)
    {
        switch (topic.ToLower())
        {
            case "equipment":
                Console.WriteLine("Equipment types and their properties:\n\tLaptop: make, model, year, CPU, GPU\n\tProjector: make, model, year, Brightness, Lamp lifetime\n\tCamera: make, model, year, Lens model, Max resolution");
                return;
            default:
                Console.WriteLine("No such topic.\nAborted.");
                return;
        }
    }
    
    Console.WriteLine("Available commands:");
    Console.WriteLine("help - displays this message");
    Console.WriteLine("add <user/equipment> <parameters> - adds a user or equipment to the system.");
    Console.WriteLine("USER parameters:\n\tlogin password user_type(Student/Employee) name surname");
    Console.WriteLine("EQUIPMENT parameters:\n\tequipment_type properties\n\tEach property has its own set of parameters.\n\tType 'help equipment' for more details.");
    Console.WriteLine("select <user/equipment/clear> <user_login/equipment_id> - selects a user, equipment or clears selection.");
    Console.WriteLine("forceq <avail/unavail> - changes the availability status of the selected equipment.");
    Console.WriteLine("displayselect - displays the currently selected user or equipment.");
    Console.WriteLine("display <lease/ulease/eq/user> <params> - displays equipment depending on lease status.");
    Console.WriteLine("LEASE params:\n\tnoret - displays active leases\n\tontime - displays leases returned on time\n\toverdue - displays leases returned past the return date.\nUlease narrows the results to the currently selected user.");
    Console.WriteLine("EQ params:\n\t[avail/unavail] - displays all equipment of the selected availability.");
    Console.WriteLine("USER and ULEASE params:\n\tNone. USER displays all users, ULEASE displays all leases of the selected user.");
    Console.WriteLine("lease lease_length [lease_date] - takes the selected user and eqipment and leases it.");
    Console.WriteLine("return - takes the selected user and eqipment and returns the item.");
    Console.WriteLine("report - display a quick report.");
    Console.WriteLine("exit - exits the program.");
}
void doMiniReport()
    {
        Console.WriteLine($"Total users: {userManager.GetAllUsers().Count}");
        Console.WriteLine($"Total equipment: {equipmentManager.DisplayEquipment().Count}");
        Console.WriteLine($"Active leases: {leaseManager.DisplayeLeases(2, null).Count}");
        Console.WriteLine($"Leases returned on time: {leaseManager.DisplayeLeases(0, null).Count}");
        Console.WriteLine($"Leases returned overdue: {leaseManager.DisplayeLeases(1, null).Count}");
    }