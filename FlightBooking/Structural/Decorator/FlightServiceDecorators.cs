using FlightBooking.Interfaces;
using FlightBooking.Models;
namespace FlightBooking.Structural.Decorator
{
    public class BasicFlightService : IFlightService
    {
        private readonly Ticket _t;
        public BasicFlightService(Ticket t) => _t = t;
        public string ServiceName => "Bilet de baza"; public decimal Price => _t.FinalPrice;
        public string GetDescription() => $"Zbor {_t.Flight.FlightNumber} | Loc {_t.SeatNumber}";
        public void ShowDetails() => Console.WriteLine($"[Baza] {GetDescription()} {Price:C}");
    }
    public abstract class FlightServiceDecorator : IFlightService
    {
        protected readonly IFlightService _w;
        protected FlightServiceDecorator(IFlightService w) => _w = w;
        public virtual string ServiceName => _w.ServiceName; public virtual decimal Price => _w.Price;
        public virtual string GetDescription() => _w.GetDescription();
        public virtual void ShowDetails() => _w.ShowDetails();
    }
    public class BaggageDecorator          : FlightServiceDecorator { public BaggageDecorator(IFlightService w) : base(w) {} public override string ServiceName => _w.ServiceName + "+Bagaj"; public override decimal Price => _w.Price + 35m; public override string GetDescription() => _w.GetDescription() + " | Bagaj 23kg"; }
    public class TravelInsuranceDecorator  : FlightServiceDecorator { public TravelInsuranceDecorator(IFlightService w) : base(w) {} public override string ServiceName => _w.ServiceName + "+Asigurare"; public override decimal Price => _w.Price + 18m; public override string GetDescription() => _w.GetDescription() + " | Asigurare"; }
    public class PriorityBoardingDecorator : FlightServiceDecorator { public PriorityBoardingDecorator(IFlightService w) : base(w) {} public override string ServiceName => _w.ServiceName + "+Priority"; public override decimal Price => _w.Price + 12m; public override string GetDescription() => _w.GetDescription() + " | Priority"; }
    public class MealDecorator             : FlightServiceDecorator { public MealDecorator(IFlightService w, string m = "Standard") : base(w) {} public override string ServiceName => _w.ServiceName + "+Masa"; public override decimal Price => _w.Price + 15m; public override string GetDescription() => _w.GetDescription() + " | Masa"; }
}
