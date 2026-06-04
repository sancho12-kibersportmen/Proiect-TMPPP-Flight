using FlightBooking.Interfaces;
using FlightBooking.Models;
namespace FlightBooking.Behavioral.Observer
{
    public class FlightMonitor : IFlightSubject
    {
        private readonly List<IFlightObserver> _obs = new();
        public void Subscribe(IFlightObserver o) { _obs.Add(o); }
        public void Unsubscribe(IFlightObserver o) { _obs.Remove(o); }
        public void NotifyObservers(FlightEvent e) { foreach (var o in _obs.ToList()) o.OnFlightUpdated(e); }
        public void ReportDelay(Flight f, int min) => NotifyObservers(new FlightEvent(FlightEventType.Delayed, f, $"Zborul {f.FlightNumber} intarziat {min} minute.", 0, min));
        public void ReportGateChange(Flight f, string og, string ng) => NotifyObservers(new FlightEvent(FlightEventType.GateChanged, f, $"Poarta {f.FlightNumber}: {og}->{ng}.", og, ng));
        public void ReportCancellation(Flight f) => NotifyObservers(new FlightEvent(FlightEventType.Cancelled, f, $"Zborul {f.FlightNumber} anulat!"));
        public void ReportPriceChange(Flight f, decimal op, decimal np) => NotifyObservers(new FlightEvent(FlightEventType.PriceChanged, f, $"Pret {f.FlightNumber}: {op:C}->{np:C}.", op, np));
    }
    public class PassengerObserver : IFlightObserver
    {
        private readonly string _name, _email; private readonly List<FlightEvent> _events = new();
        public PassengerObserver(string name, string email) { _name=name; _email=email; }
        public string ObserverName => $"Pasager:{_name}";
        public void OnFlightUpdated(FlightEvent e) { _events.Add(e); Console.WriteLine($"[{ObserverName}] EMAIL {_email}: {e.Message}"); }
        public IReadOnlyList<FlightEvent> ReceivedEvents => _events.AsReadOnly();
    }
    public class AuditObserver : IFlightObserver
    {
        private readonly List<FlightEvent> _log = new();
        public string ObserverName => "Audit";
        public void OnFlightUpdated(FlightEvent e) => _log.Add(e);
        public IReadOnlyList<FlightEvent> AuditLog => _log.AsReadOnly();
    }
}
