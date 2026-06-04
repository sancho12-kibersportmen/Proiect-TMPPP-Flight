using FlightBooking.Interfaces;
using FlightBooking.Models;
namespace FlightBooking.Behavioral.Strategy
{
    public class SortByPriceAscending  : IFlightSortStrategy { public string StrategyName => "Pret ASC";  public IEnumerable<Flight> Sort(IEnumerable<Flight> f) => f.OrderBy(x => x.BasePrice); }
    public class SortByPriceDescending : IFlightSortStrategy { public string StrategyName => "Pret DESC"; public IEnumerable<Flight> Sort(IEnumerable<Flight> f) => f.OrderByDescending(x => x.BasePrice); }
    public class SortByDuration        : IFlightSortStrategy { public string StrategyName => "Durata";    public IEnumerable<Flight> Sort(IEnumerable<Flight> f) => f.OrderBy(x => x.Duration); }
    public class SortByDepartureTime   : IFlightSortStrategy { public string StrategyName => "Ora";       public IEnumerable<Flight> Sort(IEnumerable<Flight> f) => f.OrderBy(x => x.DepartureTime); }
    public class FilterByMaxPrice      : IFlightFilterStrategy { private readonly decimal _m; public FilterByMaxPrice(decimal m) => _m = m; public string StrategyName => $"Max {_m:C}"; public IEnumerable<Flight> Filter(IEnumerable<Flight> f) => f.Where(x => x.BasePrice <= _m); }
    public class FilterByClass         : IFlightFilterStrategy { private readonly SeatClass _c; public FilterByClass(SeatClass c) => _c = c; public string StrategyName => $"Clasa {_c}"; public IEnumerable<Flight> Filter(IEnumerable<Flight> f) => f.Where(x => x.Class == _c); }
    public class FlightSearchContext
    {
        private IFlightSortStrategy? _sort; private IFlightFilterStrategy? _filter;
        public void SetSortStrategy(IFlightSortStrategy s) => _sort = s;
        public void SetFilterStrategy(IFlightFilterStrategy f) => _filter = f;
        public IEnumerable<Flight> Execute(IEnumerable<Flight> flights)
        { var r = flights; if (_filter != null) r = _filter.Filter(r); if (_sort != null) r = _sort.Sort(r); return r.ToList(); }
    }
}
