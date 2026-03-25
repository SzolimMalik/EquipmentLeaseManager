namespace Serwis;

public enum UserType
{
    Student, Employee
}
public class User
{
    private static int globalId;
    private int localID;
    private string login;
    private string pass;
    private UserType type;
    private string name ;
    private string surname;

    public User(string login, string pass, UserType type, string name, string surname)
    {
        this.localID = globalId++;
        this.login = login;
        this.pass = pass;
        this.type = type;
        this.name = name;
        this.surname = surname;
    }
    public String GetLogin()
    {
        return login;
    }
    public String GetPass()
    {
        return pass;
    }
    public UserType GetUserType()
    {
        return type;
    }
    public String GetName()
    {
        return name;
    }
    public String GetSurname()
    {
        return surname;
    }
    public String GetID()
    {
        return localID.ToString();
    }
}
