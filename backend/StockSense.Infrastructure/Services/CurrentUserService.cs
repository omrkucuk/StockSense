using Microsoft.AspNetCore.Http;
using StockSense.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Infrastructure.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        } 

        public Guid UserId
        {
            get
            {
                var value = _httpContextAccessor.HttpContext?.User
                    .FindFirstValue(ClaimTypes.NameIdentifier);
                return Guid.TryParse(value, out var id) ? id : Guid.Empty;
            }
        }

        public string UserName
        {
            get => _httpContextAccessor.HttpContext?.User
                .FindFirstValue(ClaimTypes.Name) ?? "System"; 
        }

        //public string Role
        //{
        //    get => _httpContextAccessor.HttpContext?.User
        //        .FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        //}

        public bool IsAuthenticated
        {
            get => _httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;
        }

        public IEnumerable<string> Roles =>
            _httpContextAccessor.HttpContext?.User
            .FindAll(ClaimTypes.Role)
            .Select(x => x.Value)
            ?? Enumerable.Empty<string>();

        public bool IsInRole(string roleName)
        {
            return Roles.Contains(roleName);
        }
    }
}
