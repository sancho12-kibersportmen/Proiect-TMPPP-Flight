namespace FlightBooking.Interfaces
{
    public interface INotification
    {
        string Channel { get; }
        void Send(string recipient, string subject, string body);
    }
}
