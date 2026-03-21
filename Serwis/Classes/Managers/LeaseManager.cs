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
        int maxLeases = user.GetType() == UserType.Normal ? 2 : 5;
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
            Console.WriteLine($"Equipment returned after the return date.\n");
            double fine = days*FineDaily;
            fine += Math.Floor(days / (double)PeriodLength)*FinePerPeriod;
            Console.WriteLine($"Calculated fine: {fine}");
        }
    }

    public Lease FindLease(Equipment equipment)
    {
        return leases.Find(lease => lease.GetLeasedEquipment() == equipment);
    }
}