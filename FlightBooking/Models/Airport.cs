namespace FlightBooking.Models
{
    public class Airport
    {
        public string Code    { get; private set; }
        public string Name    { get; private set; }
        public string City    { get; private set; }
        public string Country { get; private set; }
        public Airport(string code, string name, string city, string country)
        { Code = code; Name = name; City = city; Country = country; }
        public override string ToString() => $"{Code} – {City}, {Country}";
    }
}
