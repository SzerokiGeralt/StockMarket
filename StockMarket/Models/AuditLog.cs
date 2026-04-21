namespace StockMarket.Models
{
    public class AuditLog
    {
        public int Id { get; set; }
        public List<AuditEntry> Logs { get; set; }
    }
}
