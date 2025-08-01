using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealtcareApi.Data;
using HealtcareApi.Dtos.User;
using HealtcareApi.Interfaces;
using HealtcareApi.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace HealtcareApi.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly HealthCareContext _context;
        public UserRepository(HealthCareContext context)
        {
            _context = context;
        }

        // public async Task<User> CreateAsync(User user)
        // {
        //     await _context.Users.AddAsync(user);
        //     await _context.SaveChangesAsync();
        //     return user;
        // }

        public async Task<User> DeleteAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null || user.IsDeleted)
                return null;
            // _context.Users.Remove(user);
            user.IsDeleted = true;
            await _context.SaveChangesAsync();

            return user;

        }

        public async Task<List<User>> GetAllAsync()
        {
            return await _context.Users
            .Where(p => !p.IsDeleted)
            .ToListAsync();
        }

        // public async Task<User?> GetByIdAsync(int id)
        // {
        //     return await _context.Users.FindAsync(id);
        // }

        // public async Task<User?> GetByUsernameAsync(string username)
        // {
        //     return await _context.Users.FirstOrDefaultAsync(u=>u.Username == username);
        // }

        public async Task<User> UpdateAsync(int id, UpdateUserDtos userDto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return null;
            }
            user.Username = userDto.Username;
            user.Email = userDto.Email;
            user.Role = userDto.Role;

            await _context.SaveChangesAsync();
            return user;
        }
    }
}