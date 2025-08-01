using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealtcareApi.Dtos.User;
using HealtcareApi.Models;

namespace HealtcareApi.Mappers
{
    public static class UserMapper
    {
        public static UserDtos ToUserDto(this User userModel)
        {
            return new UserDtos
            {
                UserId = userModel.UserId,
                Username = userModel.Username,
                Email = userModel.Email,
                Role = userModel.Role,
            };
        }

        public static User ToCreateDto(this CreateUserDtos userDtos)
        {
            return new User
            {
                Username = userDtos.Username,
                Email = userDtos.Email,
                Role = userDtos.Role,
                CreatedAt = userDtos.CreatedAt,
            };
        }
    }
}