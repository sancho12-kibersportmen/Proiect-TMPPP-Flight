using FlightBooking.Data;
using FlightBooking.Interfaces;
using FlightBooking.Models;

namespace FlightBooking.Services
{
    public class StandardPricingStrategy : IPricingStrategy
    { public decimal Calculate(Flight flight) => flight.BasePrice; }

    public class BookingService : IBookingService
    {
        private readonly IReservationRepository _repo;
        private readonly IPricingStrategy _pricing;
        private readonly IFlightRepository _flightRepo;

        public BookingService(IReservationRepository repo, IPricingStrategy pricing, IFlightRepository flightRepo)
        { _repo = repo; _pricing = pricing; _flightRepo = flightRepo; }

        public Reservation CreateReservation(Passenger passenger, Flight flight, string seatNumber)
        {
            if (!flight.HasAvailableSeats())
                throw new InvalidOperationException($"Zborul {flight.FlightNumber} nu are locuri.");
            var price = _pricing.Calculate(flight);
            var ticket = new Ticket(flight, passenger, seatNumber, price);
            var res = new Reservation(passenger);
            res.AddTicket(ticket);
            flight.ReserveSeat();
            if (_flightRepo is JsonFlightRepository jfr) jfr.SaveState();
            _repo.Save(res);
            return res;
        }

        public void ConfirmReservation(string id) { var r = Get(id); r.MarkAsPaid(); _repo.Save(r); }
        public void CancelReservation(string id)  { var r = Get(id); r.Cancel();     _repo.Save(r); }
        public Reservation? GetReservation(string id) => _repo.GetById(id);
        private Reservation Get(string id) => _repo.GetById(id) ?? throw new KeyNotFoundException($"'{id}' nu exista.");
    }
}
