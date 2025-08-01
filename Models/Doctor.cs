using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HealtcareApi.Models
{
    public class Doctor
    {
        public int DoctorId { get; set; }

    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; }

    [Required]
    [MaxLength(50)]
    public string LastName { get; set; }

    [MaxLength(100)]
    public string Specialization { get; set; }

    [MaxLength(15)]
    public string PhoneNumber { get; set; }

    [EmailAddress]
    public string Email { get; set; }

    public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

    }
}