namespace Serwis;
public class LeaseManager
{
    private List<Lease> leases = new List<Lease>();
    double FineDaily = 0.75;
    double FinePerPeriod = 25;
    int PeriodLength = 7; // in days
    public void AddLease(User user, Equipment equipment, int howLong)
    {
        List<Lease> currentLeases = DisplayeLeases(2, user);  
        int maxLeases = user.GetUserType() == UserType.Student ? 2 : 5;
        Console.WriteLine(currentLeases.Count + " " + maxLeases);
        if(currentLeases.Count >= maxLeases)
        {
            currentLeases.ForEach(lease => Console.WriteLine($"Lease: {lease.GetIsOnTime()} "));
            Console.WriteLine("User has reached the maximum number of leases");
            return;
        }
        if(!equipment.IsAvailable()){
            Console.WriteLine("Equipment is not available");
            return;
        }
        leases.Add(new Lease(user, equipment, howLong));
        equipment.ToggleAvailability();
        //Console.WriteLine("Lease added successfully");
    }
    public void AddLease(User user, Equipment equipment, int howLong, String date)
    {
        List<Lease> currentLeases = DisplayeLeases(2, user);
        int maxLeases = user.GetUserType() == UserType.Student ? 2 : 5;
        if(currentLeases.Count >= maxLeases)
        {
            Console.WriteLine(currentLeases.Count + " " + maxLeases);
            Console.WriteLine("User has reached the maximum number of leases");
            return;
        }
        if(!equipment.IsAvailable()){
            Console.WriteLine("Equipment is not available");
            return;
        }
        leases.Add(new Lease(user, equipment, howLong, date));
        equipment.ToggleAvailability();
        //Console.WriteLine("Lease added successfully");
    }

    public void ReturnEquipment(User user, Equipment equipment)
    {
        Lease lease = FindLease(equipment);
        if(lease == null || lease.GetLeaser() != user)
        {
            Console.WriteLine("No such lease found");
            return;
        }
        if(!equipment.IsAvailable()){equipment.ToggleAvailability();}
        
        int days = lease.IsOnTime(DateTime.Today.ToString("yyyy-MM-dd"));
        Console.WriteLine($"Equipment returned. Days since return date: {days}");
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
        return leases.Find(lease => {return lease.GetLeasedEquipment() == equipment && lease.GetIsOnTime() == null;});
    }
    public List<Lease> DisplayLeases(int mode)
    {
        List<Lease> filteredLeases = new List<Lease>(leases);
        switch (mode)        {
            case 0:
                filteredLeases = leases.FindAll(lease => lease.GetIsOnTime() == true);
                break;
            case 1:
                filteredLeases = leases.FindAll(lease => lease.GetIsOnTime() == false);
                break;
            case 2:
                filteredLeases = leases.FindAll(lease => lease.GetIsOnTime() == null);
                break;
            default:
                //Console.WriteLine("");
                break;
        }
        return filteredLeases;
    }
    public List<Lease> DisplayeLeases(int mode, User? user)
    {
        List<Lease> filteredLeases = DisplayLeases(mode);
        if (user != null)
        {
            filteredLeases = filteredLeases.FindAll(lease => lease.GetLeaser() == user);
        }
        return filteredLeases;
    }
}