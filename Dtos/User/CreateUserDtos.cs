using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HealtcareApi.Dtos.User
{
    public class CreateUserDtos
    {
        [Required]
        public string Username { get; set; }

       [Required]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
    public string Password { get; set; }

    [Required]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; }

    [Required]
    public string Role { get; set; }  // e.g., Admin, Staff

        public DateTime CreatedAt { get; set; } = DateTime.Now;

    }
}