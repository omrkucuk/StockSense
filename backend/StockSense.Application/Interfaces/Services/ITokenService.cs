using StockSense.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Interfaces.Services
{
    public interface ITokenService
    {
        Task<TokenResult> GenerateTokenAsync(AppUser user);
    }

    public class TokenResult
    {
        public string AccessToken { get; set; }
        public DateTime ExpiresAt { get; set; }
        public string Role { get; set; }
    }
}
