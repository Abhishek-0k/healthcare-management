using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HealtcareApi.Models
{
    public class User
    {
         public int UserId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Username { get; set; }

    [Required]
    public string PasswordHash { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string Role { get; set; }  // e.g., Admin, Staff

        public string RefreshToken { get; set; }= string.Empty;
        public DateTime RefreshTokenExpiry { get; set; }
        
    public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        // public object Id { get; internal set; }
    }
}