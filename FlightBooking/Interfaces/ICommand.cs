namespace FlightBooking.Interfaces
{
    public interface ICommand
    { string CommandName { get; } void Execute(); void Undo(); bool CanUndo { get; } }
}
