using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealtcareApi.Dtos
{
    public class AppointmentResponse
{
    public int AppointmentId { get; set; }
    public string PatientName { get; set; }
    public string DoctorName { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string Reason { get; set; }
    public string Status { get; set; }
}


}