using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace HealtcareApi.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }

    [Required]
    public int PatientId { get; set; }

    [Required]
    public int DoctorId { get; set; }

    [Required]
    public DateTime AppointmentDate { get; set; }

    [MaxLength(255)]
    public string Reason { get; set; }

    [MaxLength(20)]
    public string Status { get; set; } = "Scheduled";  // Scheduled, Completed, Cancelled

    public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation properties
    [ForeignKey("PatientId")]
    public Patient Patient { get; set; }

    [ForeignKey("DoctorId")]
    public Doctor Doctor { get; set; }
    }
}