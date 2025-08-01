using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealtcareApi.Dtos.User;
using HealtcareApi.Models;

namespace HealtcareApi.Interfaces
{
    public interface IUserRepository
    {
        Task<List<User>> GetAllAsync();
        // Task<User?> GetByIdAsync(int id); // Use ? mark because FirstOrDefault can be Null
        // Task<User> CreateAsync(User userModel);
        Task<User> UpdateAsync(int id, UpdateUserDtos userDto);
        Task<User> DeleteAsync(int id);
    }
}