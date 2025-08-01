using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealtcareApi.Dtos.User
{
    public class UpdateAppointmentRequest
    {
        public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string Reason { get; set; }
    public string Status { get; set; }
    }
}