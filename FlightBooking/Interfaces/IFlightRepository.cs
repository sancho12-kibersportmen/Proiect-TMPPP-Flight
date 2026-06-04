using FlightBooking.Models;
namespace FlightBooking.Interfaces
{
    public interface IFlightRepository
    {
        void Add(Flight flight);
        Flight? GetByFlightNumber(string flightNumber);
        IEnumerable<Flight> GetAll();
        IEnumerable<Flight> Search(string originCode, string destinationCode, DateTime date, SeatClass? seatClass = null);
    }
}
