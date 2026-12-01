using System;
using System.Collections.Generic;
using System.Security;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Threading;

class User
{
    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Salt { get; set; } = string.Empty;
    public string[] Roles { get; set; } = Array.Empty<string>();
}

class Protector
{
    private static Dictionary<string, User> _users = new Dictionary<string, User>();

    public static User Register(string userName, string password, string[]? roles = null)
    {
        if (_users.ContainsKey(userName))
        {
            throw new Exception("Користувач вже існує");
        }

        byte[] saltBytes = RandomNumberGenerator.GetBytes(16);
        byte[] hashBytes = Rfc2898DeriveBytes.Pbkdf2(password, saltBytes, 10000, HashAlgorithmName.SHA256, 32);

        var user = new User
        {
            Login = userName,
            Salt = Convert.ToBase64String(saltBytes),
            PasswordHash = Convert.ToBase64String(hashBytes),
            Roles = roles ?? Array.Empty<string>()
        };

        _users[userName] = user;
        return user;
    }

    public static bool CheckPassword(string userName, string password)
    {
        if (!_users.ContainsKey(userName))
        {
            return false;
        }

        var user = _users[userName];
        byte[] saltBytes = Convert.FromBase64String(user.Salt);
        byte[] hashBytes = Rfc2898DeriveBytes.Pbkdf2(password, saltBytes, 10000, HashAlgorithmName.SHA256, 32);
        string computedHash = Convert.ToBase64String(hashBytes);

        return computedHash == user.PasswordHash;
    }

    public static void LogIn(string userName, string password)
    {
        if (CheckPassword(userName, password))
        {
            var identity = new GenericIdentity(userName, "OIBAuth");
            var principal = new GenericPrincipal(identity, _users[userName].Roles);
            Thread.CurrentPrincipal = principal;
            Console.WriteLine($"Вхід виконано: {userName}");
        }
        else
        {
            Thread.CurrentPrincipal = null;
            Console.WriteLine($"Помилка входу для: {userName}");
        }
    }
}

class Program
{
    static void OnlyForAdminsFeature()
    {
        if (Thread.CurrentPrincipal == null)
        {
            throw new SecurityException("Thread.CurrentPrincipal cannot be null.");
        }

        if (!Thread.CurrentPrincipal.IsInRole("Admins"))
        {
            throw new SecurityException("User must be a member of Admins to access this feature.");
        }

        Console.WriteLine("You have access to this secure feature.");
    }

    static void Main()
    {
        Protector.Register("admin1", "pass1234", new[] { "Admins" });
        Protector.Register("manager1", "pass1234", new[] { "Managers" });
        Protector.Register("user1", "pass1234", new[] { "Users" });
        Protector.Register("guest1", "pass1234", Array.Empty<string>());

        Protector.LogIn("admin1", "pass1234");
        TryAccess();

        Protector.LogIn("manager1", "pass1234");
        TryAccess();

        Protector.LogIn("user1", "pass1234");
        TryAccess();

        Protector.LogIn("guest1", "pass1234");
        TryAccess();
    }

    static void TryAccess()
    {
        try
        {
            OnlyForAdminsFeature();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{ex.GetType().Name}: {ex.Message}");
        }
    }
}