using FlightBooking.Interfaces;
using FlightBooking.Models;
namespace FlightBooking.Factories.Builder
{
    public class FlightBuilder : IFlightRouteBuilder
    {
        private string _num = "XX000"; private Airport _orig = new("KIV","Chisinau","Chisinau","Moldova");
        private Airport _dest = new("OTP","Otopeni","Bucuresti","Romania");
        private DateTime _dep = DateTime.UtcNow.AddDays(1); private DateTime _arr = DateTime.UtcNow.AddDays(1).AddHours(2);
        private SeatClass _cls = SeatClass.Economy; private decimal _price = 99m; private int _seats = 150;
        public IFlightRouteBuilder WithFlightNumber(string n)  { _num   = n;    return this; }
        public IFlightRouteBuilder WithOrigin(Airport o)       { _orig  = o;    return this; }
        public IFlightRouteBuilder WithDestination(Airport d)  { _dest  = d;    return this; }
        public IFlightRouteBuilder WithDeparture(DateTime d)   { _dep   = d;    return this; }
        public IFlightRouteBuilder WithArrival(DateTime a)     { _arr   = a;    return this; }
        public IFlightRouteBuilder WithClass(SeatClass c)      { _cls   = c;    return this; }
        public IFlightRouteBuilder WithBasePrice(decimal p)    { _price = p;    return this; }
        public IFlightRouteBuilder WithSeats(int s)            { _seats = s;    return this; }
        public Flight Build()
        {
            if (_arr <= _dep) throw new InvalidOperationException("Sosirea trebuie dupa plecare.");
            if (_price <= 0)  throw new InvalidOperationException("Pretul trebuie pozitiv.");
            return new Flight(_num, _orig, _dest, _dep, _arr, _cls, _price, _seats);
        }
        public FlightBuilder Reset() { _num="XX000"; _cls=SeatClass.Economy; _price=99m; _seats=150; return this; }
    }
    public class FlightDirector
    {
        private readonly IFlightRouteBuilder _b;
        public FlightDirector(IFlightRouteBuilder b) => _b = b;
        public Flight BuildEconomyShortHaul(string num, Airport orig, Airport dest, DateTime dep, decimal price = 89m, int seats = 150)
            => _b.WithFlightNumber(num).WithOrigin(orig).WithDestination(dest).WithDeparture(dep).WithArrival(dep.AddHours(2)).WithClass(SeatClass.Economy).WithBasePrice(price).WithSeats(seats).Build();
        public Flight BuildBusinessLongHaul(string num, Airport orig, Airport dest, DateTime dep, decimal price = 650m, int seats = 30)
            => _b.WithFlightNumber(num).WithOrigin(orig).WithDestination(dest).WithDeparture(dep).WithArrival(dep.AddHours(5)).WithClass(SeatClass.Business).WithBasePrice(price).WithSeats(seats).Build();
    }
}
