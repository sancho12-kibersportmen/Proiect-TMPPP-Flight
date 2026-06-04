using FlightBooking.Models;
namespace FlightBooking.Interfaces
{
    public interface ITicketFormatter { string Format(Ticket ticket); }
    public interface IBoardingPass { string Generate(Ticket ticket); void Print(); }
    public interface IOutputFactory
    {
        ITicketFormatter CreateTicketFormatter();
        IBoardingPass CreateBoardingPass(Ticket ticket);
    }
}
