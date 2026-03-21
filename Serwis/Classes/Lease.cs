namespace Serwis;

public class Lease
{
    private User leaser;
    private Equipment leasedEquipment;
    private DateOnly leaseDate;
    private DateOnly returnDate;

    public Lease(User leaser, Equipment leasedEquipment, int howLong, String date)
    {
        this.leaser = leaser;
        this.leasedEquipment = leasedEquipment;
        
        this.leaseDate = DateOnly.Parse(date);
        this.returnDate = leaseDate.AddDays(howLong);
        
    }
    public Lease(User leaser, Equipment leasedEquipment, int howLong)
    {
        this.leaser = leaser;
        this.leasedEquipment = leasedEquipment;
        this.leaseDate = DateOnly.Parse(DateTime.Today.ToString("yyyy-MM-dd"));
        this.returnDate = leaseDate.AddDays(howLong);
    }
    public User GetLeaser()
    {
        return leaser;
    }
    public Equipment GetLeasedEquipment() { return leasedEquipment; }
    public int IsOnTime(String date)
    {
        DateOnly returnDateTwo = DateOnly.Parse(date);
        
        return returnDate.CompareTo(returnDateTwo);
    }
}