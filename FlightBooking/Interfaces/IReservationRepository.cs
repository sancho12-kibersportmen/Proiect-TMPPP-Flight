using FlightBooking.Models;
namespace FlightBooking.Interfaces
{
    public interface IReservationRepository
    {
        void Save(Reservation reservation);
        Reservation? GetById(string id);
        IEnumerable<Reservation> GetByPassengerEmail(string email);
        IEnumerable<Reservation> GetAll();
    }
}
