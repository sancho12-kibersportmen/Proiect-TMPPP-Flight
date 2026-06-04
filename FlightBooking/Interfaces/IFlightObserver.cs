using FlightBooking.Models;
namespace FlightBooking.Interfaces
{
    public interface IFlightObserver { string ObserverName { get; } void OnFlightUpdated(FlightEvent e); }
    public interface IFlightSubject
    { void Subscribe(IFlightObserver o); void Unsubscribe(IFlightObserver o); void NotifyObservers(FlightEvent e); }
    public enum FlightEventType { PriceChanged, SeatsUpdated, Delayed, Cancelled, GateChanged }
    public class FlightEvent
    {
        public FlightEventType EventType { get; }
        public Flight Flight { get; }
        public string Message { get; }
        public object? OldValue { get; }
        public object? NewValue { get; }
        public DateTime OccurredAt { get; } = DateTime.UtcNow;
        public FlightEvent(FlightEventType t, Flight f, string msg, object? ov = null, object? nv = null)
        { EventType = t; Flight = f; Message = msg; OldValue = ov; NewValue = nv; }
    }
}
