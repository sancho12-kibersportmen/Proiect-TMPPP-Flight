using FlightBooking.Models;
namespace FlightBooking.Interfaces
{
    public interface IFlightRouteBuilder
    {
        IFlightRouteBuilder WithFlightNumber(string n); IFlightRouteBuilder WithOrigin(Airport o);
        IFlightRouteBuilder WithDestination(Airport d); IFlightRouteBuilder WithDeparture(DateTime d);
        IFlightRouteBuilder WithArrival(DateTime a);    IFlightRouteBuilder WithClass(SeatClass c);
        IFlightRouteBuilder WithBasePrice(decimal p);   IFlightRouteBuilder WithSeats(int s);
        Flight Build();
    }
}
