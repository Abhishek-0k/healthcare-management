using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using HealtcareApi.Data;
using HealtcareApi.Dtos;
using HealtcareApi.Dtos.User;
using HealtcareApi.Interfaces;
using HealtcareApi.Mappers;
using HealtcareApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HealtcareApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly HealthCareContext _context;

        private IAuthService service;

        public AuthController(HealthCareContext context, IAuthService service)
        {
            this._context = context;
            this.service = service;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUserById(int id)
        {
            var user = await service.GetByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }


        [HttpPost("register")]
        public async Task<ActionResult> Register(CreateUserDtos request)
        {
            if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 6)
            {
                return BadRequest("Password must be at least 6 characters long.");
            }

            if (string.IsNullOrWhiteSpace(request.Email) || !new EmailAddressAttribute().IsValid(request.Email))
            {
                return BadRequest("Invalid email address.");
            }
            var emailExists = await _context.Users.AnyAsync(u => u.Email == request.Email);
            if (emailExists)
            {
                return BadRequest("Email already exists.");
            }


            if (!Regex.IsMatch(request.Username, @"^[a-zA-Z0-9_]+$"))
            {
                return BadRequest("Username can only contain letters, numbers, and underscores.");
            }


            var userExists = await _context.Users.AnyAsync(u => u.Username == request.Username);
            if (userExists)
            {
                return BadRequest("Username already exists.");
            }

            var user = request.ToCreateDto();
            user.Email = request.Email; 
            var hasher = new PasswordHasher<User>();
            user.PasswordHash = hasher.HashPassword(user, request.Password);

            await service.CreateAsync(user);

            return CreatedAtAction(nameof(GetUserById), new { id = user.UserId }, user.ToUserDto());
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login(AuthDto request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);

            if (user == null)
            {
                return NotFound(new { message = "User not found" }); // 404 for missing user
            }

            var result = new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, request.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                return Unauthorized(new { message = "Invalid password" }); // 401 for wrong password
            }

            var token = await service.LoginAsync(request);
            if (token == null)
                return BadRequest("Username/Password is wrong");

            return Ok(token);

        }


        [HttpPost("refresh-token")]
        public async Task<ActionResult<TokenResponseDto>> RefreshToken([FromBody] RefreshTokenDto request)
        {
            var token = await service.RefreshTokenAsync(request);
            if (token == null)
                return BadRequest("Invalid/Expired Token");

            return Ok(token);
        }


        [HttpGet("Auth-endpoint")]
        [Authorize]
        public ActionResult AuthCheck()
        {
            return Ok("User is Authorized!");
        }


        [HttpGet("Admin-endpoint")]
        [Authorize(Roles = "Admin")]
        public ActionResult AdminCheck()
        {
            return Ok();
        }
    }
}