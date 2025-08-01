using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealtcareApi.Dtos.User
{
    public class UserDtos
    {
        public int UserId { get; set; }

    
        public string Username { get; set; }

    
        public string Email { get; set; }

    
        public string Role { get; set; }  // e.g., Admin, Staff

    }
}