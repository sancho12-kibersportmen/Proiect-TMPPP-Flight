using FlightBooking.Interfaces;
using FlightBooking.Models;
using FlightBooking.Services;
namespace FlightBooking.Structural.Proxy
{
    public enum UserRole { Guest, RegisteredUser, PremiumUser, Admin }
    public class UserContext { public string UserId { get; } public UserRole Role { get; } public bool IsActive { get; } public UserContext(string id, UserRole r, bool active = true) { UserId = id; Role = r; IsActive = active; } }
    public class CachedFlightSearchProxy
    {
        private readonly FlightSearchService _svc; private readonly Dictionary<string, (List<Flight> r, DateTime t)> _cache = new(); private readonly TimeSpan _ttl;
        public int CacheHits { get; private set; } public int CacheMisses { get; private set; } public int ReusedCount => CacheHits;
        public CachedFlightSearchProxy(FlightSearchService svc, TimeSpan? ttl = null) { _svc = svc; _ttl = ttl ?? TimeSpan.FromMinutes(5); }
        public IEnumerable<Flight> Search(string o, string d, DateTime date, SeatClass? cls = null)
        {
            var k = $"{o}|{d}|{date:yyyyMMdd}|{cls}";
            if (_cache.TryGetValue(k, out var e) && DateTime.UtcNow - e.t < _ttl) { CacheHits++; return e.r; }
            CacheMisses++; var r = _svc.Search(o, d, date, cls).ToList(); _cache[k] = (r, DateTime.UtcNow); return r;
        }
        public void PrintStats() => Console.WriteLine($"[Cache] Hits:{CacheHits} Misses:{CacheMisses}");
    }
    public class AuthenticatedBookingProxy
    {
        private readonly IBookingService _svc; private readonly UserContext _u;
        public AuthenticatedBookingProxy(IBookingService svc, UserContext u) { _svc = svc; _u = u; }
        public Reservation CreateReservation(Passenger p, Flight f, string seat)
        {
            if (!_u.IsActive) throw new UnauthorizedAccessException("Cont suspendat.");
            if (_u.Role == UserRole.Guest) throw new UnauthorizedAccessException("Utilizatorii Guest nu pot rezerva.");
            if (f.Class == SeatClass.FirstClass && _u.Role < UserRole.PremiumUser) throw new UnauthorizedAccessException("First Class doar pentru Premium.");
            return _svc.CreateReservation(p, f, seat);
        }
        public void CancelReservation(string id) { if (!_u.IsActive) throw new UnauthorizedAccessException("Cont suspendat."); _svc.CancelReservation(id); }
        public Reservation? GetReservation(string id) => _svc.GetReservation(id);
        public void ConfirmReservation(string id) => _svc.ConfirmReservation(id);
    }
}
