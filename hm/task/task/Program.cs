using System;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }

    public User(int id, string name, string email)
    {
        Id = id;
        Name = name;
        Email = email;
    }
}

public class UserService
{
    private User[] users;

    public UserService(User[] initialUsers)
    {
        users = new User[initialUsers.Length];
        Array.Copy(initialUsers, users, initialUsers.Length);
    }


    public bool Create(User user)
    {
        if (Array.Exists(users, u => u != null && u.Id == user.Id))
        {
            return false;
        }


        User[] newUsers = new User[users.Length + 1];


        Array.Copy(users, newUsers, users.Length);


        newUsers[newUsers.Length - 1] = user;


        users = newUsers;

        return true;
    }


    public User GetById(int id)
    {
        return Array.Find(users, u => u != null && u.Id == id);
    }


    public User[] GetAll()
    {
        return Array.FindAll(users, u => u != null);
    }


    public bool Delete(int id)
    {
        int index = Array.FindIndex(users, u => u != null && u.Id == id);
        if (index == -1)
            return false;


        User[] newUsers = new User[users.Length - 1];


        if (index > 0)
            Array.Copy(users, 0, newUsers, 0, index);
        if (index < users.Length - 1)
            Array.Copy(users, index + 1, newUsers, index, users.Length - index - 1);

        users = newUsers;
        return true;
    }
}


class Program
{
    static void Main()
    {
        User[] initialUsers = new User[]
        {
            new User(1, "mazahir", "maza567@gmail.com"),
            new User(2, "Gulu", "gulu@gmail.com"),
            new User(3, "Charlie", "charlie@gmail.com"),
            new User(4, "Diana", "diana@gmail.com"),
            new User(5, "Eve", "eve@gmail.com")
        };

        UserService userService = new UserService(initialUsers);


        Console.WriteLine("Yeni user elave etmek uçun melumatları daxil edin:");

        Console.Write("Id: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Name: ");
        string name = Console.ReadLine();

        Console.Write("Email: ");
        string email = Console.ReadLine();

        User newUser = new User(id, name, email);

        if (userService.Create(newUser))
        {
            Console.WriteLine("User uğurla elave edildi.");
        }
        else
        {
            Console.WriteLine("Bu Id artıq movcuddur.");
        }


        Console.Write("\nAxtarmaq istediyiniz user Id-ni daxil edin: ");
        int searchId = int.Parse(Console.ReadLine());
        User foundUser = userService.GetById(searchId);
        if (foundUser != null)
        {
            Console.WriteLine($"Tapıldı: Id={foundUser.Id}, Name={foundUser.Name}, Email={foundUser.Email}");
        }
        else
        {
            Console.WriteLine("User tapılmadı.");
        }


        Console.Write("\nSilinmesini istediyiniz user Id-ni daxil edin: ");
        int deleteId = int.Parse(Console.ReadLine());
        if (userService.Delete(deleteId))
        {
            Console.WriteLine("User silindi.");
        }
        else
        {
            Console.WriteLine("Bele Id-li user tapılmadı.");
        }


        Console.WriteLine("\nButun user-lar:");
        foreach (var user in userService.GetAll())
        {
            Console.WriteLine($"Id: {user.Id}, Name: {user.Name}, Email: {user.Email}");
        }
    }
}
