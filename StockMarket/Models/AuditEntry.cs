namespace StockMarket.Models
{
    public enum TransactionType 
    {
        Buy = 0,
        Sell = 1
    }

    public class AuditEntry
    {
        public int Id { get; set; }
        public DateTime Timestamp { get; set; }
        public int WalletId { get; set; }
        public string StockName { get; set; }
        public TransactionType Type { get; set; }
        public bool Success { get; set; }

    }
}
