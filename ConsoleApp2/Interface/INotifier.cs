namespace ConsoleApp2.Interface;

public interface INotifier
{
    void Send(string message, string recipient);
}