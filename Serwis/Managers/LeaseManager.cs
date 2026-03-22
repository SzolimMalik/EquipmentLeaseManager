namespace Serwis;
public class LeaseManager
{
    private List<Lease> leases;
    double FineDaily = 0.75;
    double FinePerPeriod = 25;
    int PeriodLength = 7; // in days
    public void AddLease(User user, Equipment equipment, int howLong)
    {
        List<Lease> currentLeases = leases.FindAll(lease => lease.GetLeaser() == user);      
        int maxLeases = user.GetUserType() == UserType.Student ? 2 : 5;
        if(currentLeases.Count >= maxLeases)
        {
            Console.WriteLine("User has reached the maximum number of leases");
            return;
        }
        if(!equipment.IsAvailable()){
            Console.WriteLine("Equipment is not available");
            return;
        }
        leases.Add(new Lease(user, equipment, howLong));
        equipment.ToggleAvailability();
        Console.WriteLine("Lease added successfully");
    }
    public void AddLease(User user, Equipment equipment, int howLong, String date)
    {
        List<Lease> currentLeases = leases.FindAll(lease => lease.GetLeaser() == user);      
        int maxLeases = user.GetUserType() == UserType.Student ? 2 : 5;
        if(currentLeases.Count >= maxLeases)
        {
            Console.WriteLine("User has reached the maximum number of leases");
            return;
        }
        if(!equipment.IsAvailable()){
            Console.WriteLine("Equipment is not available");
            return;
        }
        leases.Add(new Lease(user, equipment, howLong, date));
        equipment.ToggleAvailability();
        Console.WriteLine("Lease added successfully");
    }

    public void ReturnEquipment(User user, Equipment equipment)
    {
        Lease lease = FindLease(equipment);
        if(lease == null || lease.GetLeaser() != user)
        {
            Console.WriteLine("No such lease found");
            return;
        }
        leases.Remove(lease);
        equipment.ToggleAvailability();
        int days = lease.IsOnTime(DateTime.Today.ToString("yyyy-MM-dd"));
        if(days > 0)
        {
            Console.WriteLine($"Equipment returned after the return date.\nDays overdue: {days}");
            double fine = days*FineDaily;
            fine += Math.Floor(days / (double)PeriodLength)*FinePerPeriod;
            Console.WriteLine($"Calculated fine: {fine}");
            lease.SetIsOnTime(false);
        }
        else
        {
            Console.WriteLine("Equipment returned on time");
            lease.SetIsOnTime(true);
        }
    }

    public Lease FindLease(Equipment equipment)
    {
        return leases.Find(lease => lease.GetLeasedEquipment() == equipment);
    }
    public List<Lease> DisplayLeases(int mode)
    {
        List<Lease> filteredLeases = new List<Lease>(leases);
        switch (mode)        {
            case 1:
                filteredLeases = leases.FindAll(lease => lease.GetIsOnTime() == true);
                break;
            case 2:
                filteredLeases = leases.FindAll(lease => lease.GetIsOnTime() == false);
                break;
            case 3:
                filteredLeases = leases.FindAll(lease => lease.GetIsOnTime() == null);
                break;
            default:
                //Console.WriteLine("");
                break;
        }
        return filteredLeases;
    }
    public void DisplayeLeases(int mode, User? user)
    {
        List<Lease> filteredLeases = DisplayLeases(mode);
        if (filteredLeases.Count == 0)
        {
            Console.WriteLine("No leases found");
            return;
        }
        if (user != null)
        {
            filteredLeases = filteredLeases.FindAll(lease => lease.GetLeaser() == user);
            if (filteredLeases.Count == 0)
            {
                Console.WriteLine("No leases found for this user");
                return;
            }
        }
        foreach(Lease lease in filteredLeases)
        {
            Console.WriteLine($"Leaser: {lease.GetLeaser().GetLogin()}\nEquipment ID: {lease.GetLeasedEquipment().GetID()}\nLease date: {lease.GetLeaseDate()}\nReturn date: {lease.GetReturnDate()}\nOn time: {lease.GetIsOnTime()}");
            Console.WriteLine("-----------------------------");
        }
    }
}