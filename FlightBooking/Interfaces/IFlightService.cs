namespace FlightBooking.Interfaces
{
    public interface IFlightService
    {
        string ServiceName { get; }
        decimal Price { get; }
        string GetDescription();
        void ShowDetails();
    }
}
