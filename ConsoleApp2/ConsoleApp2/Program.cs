using System;

interface IAuthenticationService
{
    bool AuthenticateUser(string username, string password);
    bool AuthorizeUser(string username, string role);
}

class BasicAuthenticationService : IAuthenticationService
{
    private string storedUsername = "admin";
    private string storedPassword = "1234";
    private string storedRole = "Manager";

    public bool AuthenticateUser(string username, string password)
    {
        return username == storedUsername && password == storedPassword;
    }

    public bool AuthorizeUser(string username, string role)
    {
        return username == storedUsername && role == storedRole;
    }
}

class Program
{
    static void Main()
    {
        IAuthenticationService authService = new BasicAuthenticationService();
        bool isAuth = authService.AuthenticateUser("admin", "1234");
        bool isAuthorized = authService.AuthorizeUser("admin", "Manager");
        Console.WriteLine("Authenticated: " + isAuth);
        Console.WriteLine("Authorized: " + isAuthorized);
    }
}
