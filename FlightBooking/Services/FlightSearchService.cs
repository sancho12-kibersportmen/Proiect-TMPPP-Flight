using FlightBooking.Interfaces;
using FlightBooking.Models;

namespace FlightBooking.Services
{
    public class FlightSearchService
    {
        private readonly IFlightRepository _repo;
        public FlightSearchService(IFlightRepository repo) => _repo = repo;
        public IEnumerable<Flight> Search(string orig, string dest, DateTime date, SeatClass? cls = null)
            => _repo.Search(orig, dest, date, cls);
        public IEnumerable<Flight> GetAll() => _repo.GetAll();
    }

    public class PaymentService
    {
        private readonly IPaymentProcessor _proc;
        public PaymentService(IPaymentProcessor proc) => _proc = proc;
        public string PayForReservation(Reservation r, string customerId)
            => _proc.ProcessPayment(customerId, r.TotalPrice, $"Rezervare #{r.ReservationId}");
        public bool Refund(string txId, decimal amount) => _proc.Refund(txId, amount);
        public string ProcessorName => _proc.ProcessorName;
    }
}
