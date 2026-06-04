using FlightBooking.Factories;
using FlightBooking.Factories.Output;
using FlightBooking.Interfaces;
using FlightBooking.Models;
using FlightBooking.Services;
using FlightBooking.Utils;
namespace FlightBooking.Structural.Facade
{
    public class BookingFacade
    {
        private readonly FlightSearchService _search; private readonly BookingService _booking;
        private readonly PaymentService _payment; private readonly TicketOutputService _output;
        private readonly NotificationFactory _notifier;
        public BookingFacade(FlightSearchService s, BookingService b, PaymentService p, TicketOutputService o, NotificationFactory n)
        { _search = s; _booking = b; _payment = p; _output = o; _notifier = n; }
        public IEnumerable<Flight> SearchFlights(string o, string d, DateTime date, SeatClass? cls = null) => _search.Search(o, d, date, cls);
        public BookingResult BookAndPay(Passenger p, Flight f, string cid)
        {
            try { var seat = SeatGenerator.Generate(f.TotalSeats); var r = _booking.CreateReservation(p, f, seat); var tx = _payment.PayForReservation(r, cid); _booking.ConfirmReservation(r.ReservationId); r = _booking.GetReservation(r.ReservationId)!; _notifier.NotifyReservationConfirmed(r); return new(true, r.ReservationId, tx, null); }
            catch (Exception ex) { return new(false, null, null, ex.Message); }
        }
        public bool CancelBooking(string resId, string txId)
        { try { var r = _booking.GetReservation(resId); if (r == null) return false; _payment.Refund(txId, r.TotalPrice); _booking.CancelReservation(resId); _notifier.NotifyReservationCancelled(_booking.GetReservation(resId)!); return true; } catch { return false; } }
        public Reservation? GetReservation(string id) => _booking.GetReservation(id);
    }
    public record BookingResult(bool Success, string? ReservationId, string? TransactionId, string? ErrorMessage);
}
