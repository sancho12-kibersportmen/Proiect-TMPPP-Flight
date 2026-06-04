namespace FlightBooking.Models
{
    public enum TicketStatus { Pending, Confirmed, Cancelled }

    public class Ticket
    {
        public string       TicketId   { get; private set; }
        public Flight       Flight     { get; private set; }
        public Passenger    Passenger  { get; private set; }
        public string       SeatNumber { get; private set; }
        public decimal      FinalPrice { get; private set; }
        public TicketStatus Status     { get; private set; }

        public Ticket(Flight flight, Passenger passenger, string seat, decimal price,
                      TicketStatus status = TicketStatus.Pending)
        {
            TicketId   = Guid.NewGuid().ToString("N")[..8].ToUpper();
            Flight     = flight; Passenger = passenger;
            SeatNumber = seat; FinalPrice = price; Status = status;
        }

        public void Confirm()  => Status = TicketStatus.Confirmed;
        public void Cancel()   => Status = TicketStatus.Cancelled;
    }
}
