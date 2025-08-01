using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealtcareApi.Dtos
{
    public class AuthDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        
    }
}