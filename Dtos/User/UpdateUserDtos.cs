using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HealtcareApi.Dtos.User
{
    public class UpdateUserDtos
    {
        public string Username { get; set; }
[EmailAddress]
        public string Email { get; set; }

        public string Role { get; set; }
    }
}