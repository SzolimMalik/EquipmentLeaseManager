namespace Serwis;
class UserManager
{
    List<User> users = new List<User>();
    public void AddUser(List<String> data)
    {
        if (data.Count != 5)
        {
            Console.WriteLine("Invalid amount of parameters.\nAborted.");
            return;
        }
        Object obj = GetUser(data[0]);
        if (obj != null)
        {
            Console.WriteLine("User with this login already exists.\nAborted.");
            return;
        }
        UserType type;
        switch (data[2].ToLower())
        {
            case "normal":
                type = UserType.Normal;
                break;
            case "admin":
                type = UserType.Admin;
                break;
            default:
                type = UserType.Normal;
                break;
        }
        User user = new User(data[0], data[1], type, data[3], data[4]);
        users.Add(user);
        Console.WriteLine("User added successfully.");
    }
    public void RemoveUser(User user)
    {
        Object obj = GetUser(user.getLogin());
        if (obj != null)
        {
            Console.WriteLine("User with this login already exists.\nAborted.");
            return;
        }
        users.Remove(user);
    }
    public User GetUser(String login)
    {
        return users.Find(u => u.getLogin() == login);
    }
}