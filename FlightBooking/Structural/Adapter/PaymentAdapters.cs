using FlightBooking.Interfaces;
namespace FlightBooking.Structural.Adapter
{
    public class PayPalGateway  { public string ExecutePayment(string e, double a, string d) { Console.WriteLine($"[PayPal] {a:F2}$ {e}"); return $"PAYPAL-{Guid.NewGuid().ToString("N")[..8].ToUpper()}"; } public bool RefundTransaction(string id, double a) => true; }
    public class StripeGateway  { public (string id, bool ok) ChargeCard(long cents, string cur, string tok, string meta) { Console.WriteLine($"[Stripe] {cents/100.0:F2}{cur}"); return ($"ch_{Guid.NewGuid().ToString("N")[..16]}", true); } public bool CreateRefund(string id, long c) => true; }
    public class MaibBankGateway{ public (string code, string txId) ProcessTransaction(decimal amt, string card) { Console.WriteLine($"[MAIB] {amt} MDL {card}"); return ("00", Guid.NewGuid().ToString("N")[..12].ToUpper()); } public bool ReverseTransaction(string id) => true; }
    public class PayPalAdapter : IPaymentProcessor
    {
        private readonly PayPalGateway _g; public PayPalAdapter(PayPalGateway g) => _g = g;
        public string ProcessorName => "PayPal";
        public string ProcessPayment(string cid, decimal amt, string desc) => _g.ExecutePayment(cid, (double)amt, desc);
        public bool Refund(string tid, decimal amt) => _g.RefundTransaction(tid, (double)amt);
    }
    public class StripeAdapter : IPaymentProcessor
    {
        private readonly StripeGateway _g; public StripeAdapter(StripeGateway g) => _g = g;
        public string ProcessorName => "Stripe";
        public string ProcessPayment(string cid, decimal amt, string desc) { var (id, ok) = _g.ChargeCard((long)(amt*100), "EUR", $"tok_{cid[..Math.Min(8,cid.Length)]}", desc); return ok ? id : throw new Exception("Stripe failed"); }
        public bool Refund(string tid, decimal amt) => _g.CreateRefund(tid, (long)(amt*100));
    }
    public class MaibAdapter : IPaymentProcessor
    {
        private readonly MaibBankGateway _g; public MaibAdapter(MaibBankGateway g) => _g = g;
        public string ProcessorName => "MAIB";
        public string ProcessPayment(string cid, decimal amt, string desc) { var (code, txId) = _g.ProcessTransaction(amt, cid.Length >= 4 ? cid[^4..] : "0000"); return code == "00" ? txId : throw new Exception("MAIB failed"); }
        public bool Refund(string tid, decimal amt) => _g.ReverseTransaction(tid);
    }
}
