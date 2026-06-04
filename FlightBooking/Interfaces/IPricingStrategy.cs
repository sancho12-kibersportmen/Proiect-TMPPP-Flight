using FlightBooking.Models;
namespace FlightBooking.Interfaces
{
    public interface IPricingStrategy { decimal Calculate(Flight flight); }
}
