using System.ComponentModel.DataAnnotations;

namespace StockMarket.Models
{
    public class Wallet
    {
        public int Id { get; set; }
        [Required]
        public string WalletId { get; set; }
        public List<StockHolding>? Holdings { get; set; }
    }
}
