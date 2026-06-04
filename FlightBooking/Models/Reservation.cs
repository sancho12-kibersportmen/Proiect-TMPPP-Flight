namespace FlightBooking.Models
{
    public enum ReservationStatus { Created, Paid, Cancelled }

    public class Reservation
    {
        public string            ReservationId { get; private set; }
        public Passenger         Passenger     { get; private set; }
        public List<Ticket>      Tickets       { get; private set; } = new();
        public ReservationStatus Status        { get; private set; }
        public DateTime          CreatedAt     { get; private set; }
        public decimal           TotalPrice    => Tickets.Sum(t => t.FinalPrice);

        // Constructor normal
        public Reservation(Passenger passenger)
        {
            ReservationId = Guid.NewGuid().ToString("N")[..8].ToUpper();
            Passenger     = passenger;
            Status        = ReservationStatus.Created;
            CreatedAt     = DateTime.UtcNow;
        }

        // Constructor pentru restaurare din JSON
        public Reservation(Passenger passenger, string id, DateTime createdAt)
        {
            ReservationId = id;
            Passenger     = passenger;
            Status        = ReservationStatus.Created;
            CreatedAt     = createdAt;
        }

        public void AddTicket(Ticket t) => Tickets.Add(t);

        public void MarkAsPaid()
        {
            Status = ReservationStatus.Paid;
            foreach (var t in Tickets) t.Confirm();
        }

        public void Cancel()
        {
            Status = ReservationStatus.Cancelled;
            foreach (var t in Tickets) t.Cancel();
        }
    }
}
