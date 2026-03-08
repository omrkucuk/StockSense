using MediatR;
using Microsoft.AspNetCore.Identity;
using StockSense.Application.DTOs.Auth;
using StockSense.Domain.Entities;
using StockSense.Domain.Exceptions;
using StockSense.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Auth.Commands.Login
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
    {
        private readonly ITokenService _tokenService;
        private readonly UserManager<AppUser> _userManager;

        public LoginCommandHandler(ITokenService tokenService, UserManager<AppUser> userManager)
        {
            _tokenService = tokenService;
            _userManager = userManager;
        }

        public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
                throw new UnauthorizedException("Invalid email or password.");

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!isPasswordValid)
                throw new UnauthorizedException("Invalid email or password.");

            if(!user.IsActive)
                throw new ForbiddenException("Your account has been deactivated.");

            var token = await _tokenService.GenerateTokenAsync(user);

             return new AuthResponseDto
            {
                AccessToken = token.AccessToken,
                ExpiresAt = token.ExpiresAt,
                FullName = $"{user.FirstName} {user.LastName}",
                Email = user.Email,
                Role = token.Role
            };
        }
    }
}
