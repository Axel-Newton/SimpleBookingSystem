namespace ConsoleApp2;

public class Booking
{
    public string User { get; }
    
    public DateTime Time { get; }

    public Booking(DateTime time, string user)
    {
        Time = time;
        User = user;
    }
}