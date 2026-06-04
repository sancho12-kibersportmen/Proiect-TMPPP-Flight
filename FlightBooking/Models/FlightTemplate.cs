using FlightBooking.Interfaces;

namespace FlightBooking.Models
{
    public class FlightTemplate : IPrototype<FlightTemplate>
    {
        public string    FlightNumber  { get; set; } = string.Empty;
        public Airport   Origin        { get; set; } = null!;
        public Airport   Destination   { get; set; } = null!;
        public TimeOnly  DepartureTime { get; set; }
        public TimeSpan  Duration      { get; set; }
        public SeatClass Class         { get; set; }
        public decimal   BasePrice     { get; set; }
        public int       TotalSeats    { get; set; }

        public FlightTemplate() { }
        public FlightTemplate(string num, Airport origin, Airport dest,
            TimeOnly dep, TimeSpan dur, SeatClass cls, decimal price, int seats)
        { FlightNumber = num; Origin = origin; Destination = dest;
          DepartureTime = dep; Duration = dur; Class = cls; BasePrice = price; TotalSeats = seats; }

        public Flight CreateFlightForDate(DateTime date)
        {
            var dep = date.Date.AddHours(DepartureTime.Hour).AddMinutes(DepartureTime.Minute);
            return new Flight($"{FlightNumber}-{date:yyyyMMdd}", Origin, Destination,
                              dep, dep + Duration, Class, BasePrice, TotalSeats);
        }

        public FlightTemplate CloneWithClass(SeatClass cls, decimal price)
        { var c = DeepCopy(); c.Class = cls; c.BasePrice = price; return c; }

        public FlightTemplate CloneWithDepartureTime(TimeOnly t)
        { var c = DeepCopy(); c.DepartureTime = t; return c; }

        public FlightTemplate ShallowCopy() => (FlightTemplate)MemberwiseClone();

        public FlightTemplate DeepCopy() => new FlightTemplate(FlightNumber,
            new Airport(Origin.Code, Origin.Name, Origin.City, Origin.Country),
            new Airport(Destination.Code, Destination.Name, Destination.City, Destination.Country),
            DepartureTime, Duration, Class, BasePrice, TotalSeats);
    }
}
