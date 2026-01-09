using ConsoleApp2;
using ConsoleApp2.Interface;
using ConsoleApp2.Services;

class Program
{
    static void Main(string[] args)
    {
        INotifier notifier = new EmailNotifier(); 
        INotifier notifier2 = new SmsNotifier();
        
        BookingService bookingService = new BookingService(notifier);
        BookingService bookingService2 = new BookingService(notifier2);

        bookingService.CreateBooking(
            DateTime.Now, 
            "axel@mail.com"
        );

        bookingService2.CreateBooking(
            DateTime.Now.AddDays(7), 
            "elias@mail.se"
            );
    }
}
