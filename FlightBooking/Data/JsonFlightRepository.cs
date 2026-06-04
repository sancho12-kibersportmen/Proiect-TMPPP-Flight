using System.Text.Json;
using System.Text.Json.Serialization;
using FlightBooking.Interfaces;
using FlightBooking.Models;

namespace FlightBooking.Data
{
    public class JsonFlightRepository : IFlightRepository
    {
        private readonly string _path;
        private readonly List<Flight> _flights = new();
        private static readonly JsonSerializerOptions _opts = new()
        { WriteIndented = true, Converters = { new JsonStringEnumConverter() } };

        public JsonFlightRepository(string folder)
        {
            _path = Path.Combine(folder, "flights.json");
            Directory.CreateDirectory(folder);
            Load();
        }

        public void Add(Flight f) { _flights.Add(f); Save(); }
        public Flight? GetByFlightNumber(string num) => _flights.FirstOrDefault(f => f.FlightNumber.Equals(num, StringComparison.OrdinalIgnoreCase));
        public IEnumerable<Flight> GetAll() => _flights.AsReadOnly();
        public IEnumerable<Flight> Search(string o, string d, DateTime date, SeatClass? cls = null)
            => _flights.Where(f => f.Origin.Code.Equals(o, StringComparison.OrdinalIgnoreCase)
                                && f.Destination.Code.Equals(d, StringComparison.OrdinalIgnoreCase)
                                && f.DepartureTime.Date == date.Date
                                && (cls == null || f.Class == cls)
                                && f.HasAvailableSeats());

        public void SaveState() => Save(); // apelat dupa rezervare

        private void Save()
        {
            var dtos = _flights.Select(f => new DTO
            {
                FlightNumber = f.FlightNumber,
                OriginCode = f.Origin.Code, OriginName = f.Origin.Name,
                OriginCity = f.Origin.City, OriginCountry = f.Origin.Country,
                DestCode = f.Destination.Code, DestName = f.Destination.Name,
                DestCity = f.Destination.City, DestCountry = f.Destination.Country,
                DepartureTime = f.DepartureTime, ArrivalTime = f.ArrivalTime,
                Class = f.Class, BasePrice = f.BasePrice,
                TotalSeats = f.TotalSeats, AvailableSeats = f.AvailableSeats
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
                var f = new Flight(d.FlightNumber,
                    new Airport(d.OriginCode, d.OriginName, d.OriginCity, d.OriginCountry),
                    new Airport(d.DestCode,   d.DestName,   d.DestCity,   d.DestCountry),
                    d.DepartureTime, d.ArrivalTime, d.Class, d.BasePrice, d.TotalSeats);
                var reserved = d.TotalSeats - d.AvailableSeats;
                for (int i = 0; i < reserved; i++) f.ReserveSeat();
                _flights.Add(f);
            }
            Console.WriteLine($"[DB] {_flights.Count} zboruri incarcate din {_path}");
        }

        private class DTO
        {
            public string FlightNumber { get; set; } = ""; public string OriginCode { get; set; } = "";
            public string OriginName   { get; set; } = ""; public string OriginCity { get; set; } = "";
            public string OriginCountry{ get; set; } = ""; public string DestCode   { get; set; } = "";
            public string DestName     { get; set; } = ""; public string DestCity   { get; set; } = "";
            public string DestCountry  { get; set; } = "";
            public DateTime DepartureTime { get; set; } public DateTime ArrivalTime { get; set; }
            public SeatClass Class { get; set; } public decimal BasePrice { get; set; }
            public int TotalSeats { get; set; } public int AvailableSeats { get; set; }
        }
    }
}
