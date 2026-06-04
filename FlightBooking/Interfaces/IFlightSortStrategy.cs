using FlightBooking.Models;
namespace FlightBooking.Interfaces
{
    public interface IFlightSortStrategy
    { string StrategyName { get; } IEnumerable<Flight> Sort(IEnumerable<Flight> flights); }
    public interface IFlightFilterStrategy
    { string StrategyName { get; } IEnumerable<Flight> Filter(IEnumerable<Flight> flights); }
}
