using FlightBooking.Factories.Builder;
using FlightBooking.Interfaces;
using FlightBooking.Models;
namespace FlightBooking.Utils
{
    public static class DataSeeder
    {
        public static void Seed(IFlightRepository repo)
        {
            if (repo.GetAll().Any()) return; // Nu reseedăm dacă avem deja date
            var kiv = new Airport("KIV","Chisinau Int'l","Chisinau","Moldova");
            var otp = new Airport("OTP","Henri Coanda","Bucuresti","Romania");
            var cdg = new Airport("CDG","Charles de Gaulle","Paris","Franta");
            var lhr = new Airport("LHR","Heathrow","Londra","Anglia");
            var ist = new Airport("IST","Istanbul Airport","Istanbul","Turcia");
            var fra = new Airport("FRA","Frankfurt am Main","Frankfurt","Germania");
            var dir = new FlightDirector(new FlightBuilder());
            var now = DateTime.UtcNow;
            repo.Add(dir.BuildEconomyShortHaul("MV101",kiv,otp,now.AddDays(1).Date.AddHours(8),89m,150));
            repo.Add(dir.BuildEconomyShortHaul("MV102",kiv,otp,now.AddDays(1).Date.AddHours(18),79m,150));
            repo.Add(dir.BuildEconomyShortHaul("MV201",kiv,cdg,now.AddDays(3).Date.AddHours(6),189m,180));
            repo.Add(dir.BuildBusinessLongHaul("MV202",kiv,cdg,now.AddDays(3).Date.AddHours(14),420m,30));
            repo.Add(dir.BuildEconomyShortHaul("MV301",kiv,lhr,now.AddDays(5).Date.AddHours(7),145m,150));
            repo.Add(dir.BuildEconomyShortHaul("MV401",kiv,fra,now.AddDays(7).Date.AddHours(9),210m,140));
            repo.Add(dir.BuildEconomyShortHaul("MV501",kiv,ist,now.AddDays(2).Date.AddHours(16),99m,160));
        }
    }
}
