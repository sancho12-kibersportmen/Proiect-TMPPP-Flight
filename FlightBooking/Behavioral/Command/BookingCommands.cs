using FlightBooking.Interfaces;
using FlightBooking.Models;
using FlightBooking.Services;
using FlightBooking.Utils;
namespace FlightBooking.Behavioral.Command
{
    public class CreateReservationCommand : ICommand
    {
        private readonly BookingService _svc; private readonly Passenger _p; private readonly Flight _f; private readonly string _seat;
        private Reservation? _created;
        public CreateReservationCommand(BookingService svc, Passenger p, Flight f, string seat) { _svc=svc; _p=p; _f=f; _seat=seat; }
        public string CommandName => $"CreateReservation({_p.FullName},{_f.FlightNumber})";
        public bool CanUndo => _created != null;
        public void Execute() { _created = _svc.CreateReservation(_p, _f, _seat); }
        public void Undo() { if (_created == null) return; _svc.CancelReservation(_created.ReservationId); _created = null; }
        public Reservation? CreatedReservation => _created;
    }
    public class BookingCommandInvoker
    {
        private readonly Stack<ICommand> _undo = new(); private readonly Stack<ICommand> _redo = new();
        public void Execute(ICommand c) { c.Execute(); _undo.Push(c); _redo.Clear(); }
        public bool Undo() { if (_undo.Count == 0) return false; var c = _undo.Pop(); if (!c.CanUndo) return false; c.Undo(); _redo.Push(c); return true; }
        public bool Redo() { if (_redo.Count == 0) return false; var c = _redo.Pop(); c.Execute(); _undo.Push(c); return true; }
        public int UndoCount => _undo.Count; public int RedoCount => _redo.Count;
    }
}
