using FlightBooking.Models;
namespace FlightBooking.Interfaces
{
    public interface IBookingService
    {
        Reservation CreateReservation(Passenger passenger, Flight flight, string seatNumber);
        void ConfirmReservation(string reservationId);
        void CancelReservation(string reservationId);
        Reservation? GetReservation(string reservationId);
    }
}
