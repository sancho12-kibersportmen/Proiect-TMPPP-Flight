namespace FlightBooking.Models
{
    public enum SeatClass { Economy, Business, FirstClass }

    public class Flight
    {
        public string    FlightNumber   { get; private set; }
        public Airport   Origin         { get; private set; }
        public Airport   Destination    { get; private set; }
        public DateTime  DepartureTime  { get; private set; }
        public DateTime  ArrivalTime    { get; private set; }
        public SeatClass Class          { get; private set; }
        public decimal   BasePrice      { get; private set; }
        public int       TotalSeats     { get; private set; }
        public int       AvailableSeats { get; private set; }
        public TimeSpan  Duration       => ArrivalTime - DepartureTime;

        public Flight(string num, Airport origin, Airport dest,
                      DateTime dep, DateTime arr, SeatClass cls, decimal price, int seats)
        {
            FlightNumber = num; Origin = origin; Destination = dest;
            DepartureTime = dep; ArrivalTime = arr; Class = cls;
            BasePrice = price; TotalSeats = seats; AvailableSeats = seats;
        }

        public bool HasAvailableSeats() => AvailableSeats > 0;

        public void ReserveSeat()
        { if (AvailableSeats > 0) AvailableSeats--; }

        public override string ToString() =>
            $"[{FlightNumber}] {Origin.Code}→{Destination.Code} " +
            $"{DepartureTime:dd MMM HH:mm} {Class} {BasePrice:C}";
    }
}
