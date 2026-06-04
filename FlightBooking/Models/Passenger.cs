namespace FlightBooking.Models
{
    public class Passenger
    {
        public string FirstName  { get; private set; }
        public string LastName   { get; private set; }
        public string Email      { get; private set; }
        public string PassportNo { get; private set; }
        public Passenger(string fn, string ln, string email, string passport)
        { FirstName = fn; LastName = ln; Email = email; PassportNo = passport; }
        public string FullName => $"{FirstName} {LastName}";
    }
}
