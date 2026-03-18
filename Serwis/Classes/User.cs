namespace Serwis;

public enum UserType
{
    Normal, Admin
}
public class User
{
    private static int globalId;
    private int localID;
    private string login;
    private string pass;
    private UserType type;
    private string name;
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
}
