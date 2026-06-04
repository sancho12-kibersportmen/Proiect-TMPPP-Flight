using FlightBooking.Interfaces;
namespace FlightBooking.Factories.Notifications
{
    public class EmailNotification : INotification { public string Channel => "Email"; public void Send(string r, string s, string b) => Console.WriteLine($"[EMAIL] {r}: {s}"); }
    public class SmsNotification   : INotification { public string Channel => "SMS";   public void Send(string r, string s, string b) => Console.WriteLine($"[SMS] {r}: {b[..Math.Min(80,b.Length)]}"); }
    public class PushNotification  : INotification { public string Channel => "Push";  public void Send(string r, string s, string b) => Console.WriteLine($"[PUSH] {s} -> {r}"); }
}
