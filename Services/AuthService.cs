using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using HealtcareApi.Data;
using HealtcareApi.Dtos;
using HealtcareApi.Dtos.User;
using HealtcareApi.Interfaces;
using HealtcareApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace HealtcareApi.Services
{
    
        public class AuthService : IAuthService
    {
        private readonly IConfiguration configuration;
        private readonly HealthCareContext context;
        private readonly ILogger<AuthService> _logger;
        public AuthService(IConfiguration configuration, HealthCareContext context, ILogger<AuthService> logger)
        {
            this.configuration = configuration;
            this.context = context;
            this._logger = logger;
        }

        // public async Task<User?> RegisterAsync([FromBody] AuthDto request)
        // {
        //     if (await context.Users.AnyAsync(u => u.Username == request.Username))
        //         return null;
        //     var user = new User();
        //     user.Username = request.Username;
        //     user.PasswordHash = new PasswordHasher<User>()
        //         .HashPassword(user, request.Password);
        //     user.Email = request.Email;
        //     user.Role = request.Role;
        //     await context.Users.AddAsync(user);
        //     await context.SaveChangesAsync();
        //     return user;
            
        // }
        public async Task<User> CreateAsync(User user)
        {
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();
            return user;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await context.Users.FindAsync(id);
        }


        public async Task<TokenResponseDto> LoginAsync(AuthDto request)
        {
            User? user = await context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
            if (user == null)
            {
                _logger.LogWarning("Login failed: User {Username} not found.", request.Username);
                return null;
            }
            if (new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            {
                _logger.LogWarning("Login failed: Invalid password for user {Username}", request.Username);
                return null;
            }
               _logger.LogInformation("User {Username} logged in successfully.", user.Username);

            
            var token = new TokenResponseDto
            {
                AccessToken = CreateToken(user),
                RefreshToken = await GenerateAndSaveRefreshToken(user)
            };
            return token;
        }

        private async Task<string> GenerateAndSaveRefreshToken(User user)
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            var refreshToken = Convert.ToBase64String(randomNumber);
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(1);
            await context.SaveChangesAsync();
            return refreshToken;
        }

        private string CreateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name,user.Username),
                new Claim(ClaimTypes.NameIdentifier,user.UserId.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role,user.Role)

            };
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration.GetValue<string>("AppSettings:Token")!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);
            var tokenDescriptor = new JwtSecurityToken(
                issuer: configuration.GetValue<string>("AppSettings:Issuer"),
                audience: configuration.GetValue<string>("AppSettings:Audience"),
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }

        public async Task<TokenResponseDto?> RefreshTokenAsync(RefreshTokenDto request)
        {
            var user = await context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
            if (user == null || user.RefreshToken != request.RefreshToken
            || user.RefreshTokenExpiry < DateTime.UtcNow)
                return null;
            var token = new TokenResponseDto
            {
                AccessToken = CreateToken(user),
                RefreshToken = await GenerateAndSaveRefreshToken(user)
            };
            return token;
        }
    }
    }
