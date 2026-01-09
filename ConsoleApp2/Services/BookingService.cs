using ConsoleApp2.Interface;

namespace ConsoleApp2.Services;

public class BookingService
{
    private readonly INotifier _notifier;

    public BookingService(INotifier notifier)
    {
        _notifier = notifier;
    }

    public Booking CreateBooking(DateTime time, string user)
    {
        var booking = new Booking(time, user);
        
        _notifier.Send($"Booking is saved for {time}", user);
        
        return booking;
    }

}