namespace FlightBooking.Interfaces
{
    public interface IPaymentProcessor
    {
        string ProcessorName { get; }
        string ProcessPayment(string customerId, decimal amount, string description);
        bool Refund(string transactionId, decimal amount);
    }
}
