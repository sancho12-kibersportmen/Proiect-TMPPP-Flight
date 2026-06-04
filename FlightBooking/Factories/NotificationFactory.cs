using FlightBooking.Factories.Notifications;
using FlightBooking.Interfaces;
using FlightBooking.Models;
namespace FlightBooking.Factories
{
    public abstract class NotificationFactory
    {
        public abstract INotification CreateNotification();
        public void NotifyReservationConfirmed(Reservation r) { var n = CreateNotification(); n.Send(r.Passenger.Email, $"Rezervare #{r.ReservationId} confirmata", $"Zborul {r.Tickets.FirstOrDefault()?.Flight.FlightNumber} confirmat. Total: {r.TotalPrice:C}"); }
        public void NotifyReservationCancelled(Reservation r) { var n = CreateNotification(); n.Send(r.Passenger.Email, $"Rezervare #{r.ReservationId} anulata", $"Rezervarea a fost anulata. Rambursare: {r.TotalPrice:C}"); }
    }
    public class EmailNotificationFactory : NotificationFactory { public override INotification CreateNotification() => new EmailNotification(); }
    public class SmsNotificationFactory   : NotificationFactory { public override INotification CreateNotification() => new SmsNotification(); }
    public class PushNotificationFactory  : NotificationFactory { public override INotification CreateNotification() => new PushNotification(); }
}
