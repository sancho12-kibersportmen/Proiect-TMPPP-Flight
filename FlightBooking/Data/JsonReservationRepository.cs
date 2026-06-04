using System.Text.Json;
using System.Text.Json.Serialization;
using FlightBooking.Interfaces;
using FlightBooking.Models;

namespace FlightBooking.Data
{
    public class JsonReservationRepository : IReservationRepository
    {
        private readonly string _path;
        private readonly Dictionary<string, Reservation> _data = new();
        private readonly IFlightRepository _flights;
        private static readonly JsonSerializerOptions _opts = new()
        { WriteIndented = true, Converters = { new JsonStringEnumConverter() } };

        public JsonReservationRepository(string folder, IFlightRepository flights)
        {
            _path    = Path.Combine(folder, "reservations.json");
            _flights = flights;
            Directory.CreateDirectory(folder);
            Load();
        }

        public void Save(Reservation r) { _data[r.ReservationId] = r; Persist(); }
        public Reservation? GetById(string id) => _data.TryGetValue(id, out var r) ? r : null;
        public IEnumerable<Reservation> GetByPassengerEmail(string email) => _data.Values.Where(r => r.Passenger.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        public IEnumerable<Reservation> GetAll() => _data.Values.OrderByDescending(r => r.CreatedAt).ToList();

        private void Persist()
        {
            var dtos = _data.Values.Select(r =>
            {
                var t = r.Tickets.FirstOrDefault();
                return new DTO
                {
                    ReservationId = r.ReservationId, Status = r.Status, CreatedAt = r.CreatedAt,
                    FirstName = r.Passenger.FirstName, LastName = r.Passenger.LastName,
                    Email = r.Passenger.Email, PassportNo = r.Passenger.PassportNo,
                    FlightNumber = t?.Flight.FlightNumber ?? "", SeatNumber = t?.SeatNumber ?? "",
                    FinalPrice = t?.FinalPrice ?? r.TotalPrice, TicketStatus = t?.Status ?? TicketStatus.Confirmed
                };
            });
            File.WriteAllText(_path, JsonSerializer.Serialize(dtos, _opts));
        }

        private void Load()
        {
            if (!File.Exists(_path)) return;
            var dtos = JsonSerializer.Deserialize<List<DTO>>(File.ReadAllText(_path), _opts);
            if (dtos == null) return;
            foreach (var d in dtos)
            {
                var pass = new Passenger(d.FirstName, d.LastName, d.Email, d.PassportNo);
                var res  = new Reservation(pass, d.ReservationId, d.CreatedAt);
                if (!string.IsNullOrEmpty(d.FlightNumber))
                {
                    var f = _flights.GetByFlightNumber(d.FlightNumber);
                    if (f != null) res.AddTicket(new Ticket(f, pass, d.SeatNumber, d.FinalPrice, d.TicketStatus));
                }
                if      (d.Status == ReservationStatus.Paid)      res.MarkAsPaid();
                else if (d.Status == ReservationStatus.Cancelled)  res.Cancel();
                _data[res.ReservationId] = res;
            }
            Console.WriteLine($"[DB] {_data.Count} rezervari incarcate din {_path}");
        }

        private class DTO
        {
            public string ReservationId { get; set; } = ""; public ReservationStatus Status { get; set; }
            public DateTime CreatedAt { get; set; }  public string FirstName  { get; set; } = "";
            public string LastName    { get; set; } = ""; public string Email { get; set; } = "";
            public string PassportNo  { get; set; } = ""; public string FlightNumber { get; set; } = "";
            public string SeatNumber  { get; set; } = ""; public decimal FinalPrice { get; set; }
            public TicketStatus TicketStatus { get; set; }
        }
    }
}
