using Microsoft.AspNetCore.Mvc;
using StockMarket.Models;
using System.Runtime.CompilerServices;

namespace StockMarket.Controllers
{
    [ApiController]
    [Route("wallets")]
    public class WalletsController : ControllerBase
    {
        [HttpGet("{wallet_id}")]
        public List<Wallet> GetWallet(int wallet_id) 
        {
            return null;
        }

    }
}
