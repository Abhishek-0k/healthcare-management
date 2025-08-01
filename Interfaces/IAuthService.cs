using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealtcareApi.Dtos;
using HealtcareApi.Dtos.User;
using HealtcareApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace HealtcareApi.Interfaces
{
    public interface IAuthService
    {
        Task<TokenResponseDto?> LoginAsync(AuthDto request);
        Task<TokenResponseDto?> RefreshTokenAsync(RefreshTokenDto request);
        Task<User> CreateAsync(User userModel);
        Task<User?> GetByIdAsync(int id);
        // Task<User?> RegisterAsync([FromBody] AuthDto request);
    }
}