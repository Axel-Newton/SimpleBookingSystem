using ConsoleApp2.Interface;

namespace ConsoleApp2;

public class EmailNotifier : INotifier
{
    public void Send(string message, string recipient)
    {
        Console.WriteLine($"Sending email to {recipient}: {message}");
    }
}

public class SmsNotifier : INotifier
{
    public void Send(string message, string recipient)
    {
        Console.WriteLine($"Sending sms to {recipient}: {message}");
    }
}
