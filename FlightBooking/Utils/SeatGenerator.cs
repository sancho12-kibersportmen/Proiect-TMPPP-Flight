namespace FlightBooking.Utils
{
    public static class SeatGenerator
    {
        private static readonly Random _r = new();
        public static string Generate(int total) => $"{_r.Next(1, total/6+1)}{(char)('A'+_r.Next(0,6))}";
    }
}
