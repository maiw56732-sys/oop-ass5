using System;

interface INotificationService
{
    void SendNotification(string recipient, string message);
}

class EmailNotificationService : INotificationService
{
    public void SendNotification(string recipient, string message)
    {
        Console.WriteLine($"Email sent to {recipient}: {message}");
    }
}

class SmsNotificationService : INotificationService
{
    public void SendNotification(string recipient, string message)
    {
        Console.WriteLine($"SMS sent to {recipient}: {message}");
    }
}

class PushNotificationService : INotificationService
{
    public void SendNotification(string recipient, string message)
    {
        Console.WriteLine($"Push Notification sent to {recipient}: {message}");
    }
}

class Program
{
    static void Main()
    {
        INotificationService email = new EmailNotificationService();
        INotificationService sms = new SmsNotificationService();
        INotificationService push = new PushNotificationService();

        email.SendNotification("mai@example.com", "Welcome!");
        sms.SendNotification("01012345678", "Your code is 9999");
        push.SendNotification("Mai", "You have a new message");
    }
}
