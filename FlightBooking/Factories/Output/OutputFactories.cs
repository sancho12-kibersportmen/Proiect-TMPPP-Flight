using FlightBooking.Interfaces;
using FlightBooking.Models;
namespace FlightBooking.Factories.Output
{
    public class ConsoleTicketFormatter : ITicketFormatter { public string Format(Ticket t) => $"Bilet {t.TicketId} | {t.Flight.FlightNumber} | {t.Passenger.FullName} | {t.FinalPrice:C}"; }
    public class EmailTicketFormatter   : ITicketFormatter { public string Format(Ticket t) => $"<b>Bilet {t.TicketId}</b> | {t.Flight.FlightNumber} | {t.FinalPrice:C}"; }
    public class PdfTicketFormatter     : ITicketFormatter { public string Format(Ticket t) => $"[PDF] {t.TicketId} | {t.Flight.FlightNumber} | {t.FinalPrice:C}"; }
    public class ConsoleBoardingPass : IBoardingPass { private string _c = ""; public string Generate(Ticket t) { _c = $"BOARDING PASS | {t.Flight.FlightNumber} | {t.Passenger.FullName} | Loc {t.SeatNumber}"; return _c; } public void Print() => Console.WriteLine(_c); }
    public class EmailBoardingPass   : IBoardingPass { private string _c = ""; public string Generate(Ticket t) { _c = $"<b>BOARDING PASS</b> | {t.Flight.FlightNumber} | {t.Passenger.FullName}"; return _c; } public void Print() => Console.WriteLine(_c); }
    public class PdfBoardingPass     : IBoardingPass { private string _c = ""; public string Generate(Ticket t) { _c = $"[PDF BP] {t.Flight.FlightNumber} | {t.Passenger.FullName}"; return _c; } public void Print() => Console.WriteLine(_c); }
    public class ConsoleOutputFactory : IOutputFactory { public ITicketFormatter CreateTicketFormatter() => new ConsoleTicketFormatter(); public IBoardingPass CreateBoardingPass(Ticket t) { var b = new ConsoleBoardingPass(); b.Generate(t); return b; } }
    public class EmailOutputFactory   : IOutputFactory { public ITicketFormatter CreateTicketFormatter() => new EmailTicketFormatter();   public IBoardingPass CreateBoardingPass(Ticket t) { var b = new EmailBoardingPass();   b.Generate(t); return b; } }
    public class PdfOutputFactory     : IOutputFactory { public ITicketFormatter CreateTicketFormatter() => new PdfTicketFormatter();     public IBoardingPass CreateBoardingPass(Ticket t) { var b = new PdfBoardingPass();     b.Generate(t); return b; } }
    public class TicketOutputService { private readonly IOutputFactory _f; public TicketOutputService(IOutputFactory f) => _f = f; public void DisplayTicket(Ticket t) => Console.WriteLine(_f.CreateTicketFormatter().Format(t)); public void PrintBoardingPass(Ticket t) => _f.CreateBoardingPass(t).Print(); }
}
