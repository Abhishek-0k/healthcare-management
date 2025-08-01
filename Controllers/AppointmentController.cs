using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealtcareApi.Data;
using HealtcareApi.Dtos;
using HealtcareApi.Dtos.User;
using HealtcareApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HealtcareApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentController : ControllerBase
    {
        private readonly HealthCareContext _context;

        public AppointmentController(HealthCareContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAppointment(CreateAppointmentRequest request)
        {
            // Optionally check if Patient and Doctor exist first
            var patientExists = await _context.Patients.AnyAsync(p => p.PatientId == request.PatientId);
            var doctorExists = await _context.Doctors.AnyAsync(d => d.DoctorId == request.DoctorId);

            if (!patientExists || !doctorExists)
                return BadRequest("Invalid PatientId or DoctorId");

            var appointment = new Appointment
            {
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                AppointmentDate = request.AppointmentDate,
                Reason = request.Reason,
                Status = request.Status
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return Ok(appointment);
        }

        [HttpGet]
        public async Task<ActionResult<List<AppointmentResponse>>> GetAppointments()
        {
            var appointments = await _context.Appointments
                .Where(a => !a.IsDeleted)
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Select(a => new AppointmentResponse
                {
                    AppointmentId = a.AppointmentId,
                    PatientName = a.Patient.FirstName + " " + a.Patient.LastName,
                    DoctorName = a.Doctor.FirstName + " " + a.Doctor.LastName,  // or doctor first+last if you have both
                    AppointmentDate = a.AppointmentDate,
                    Reason = a.Reason,
                    Status = a.Status
                })
                .ToListAsync();

            return Ok(appointments);
        }

[HttpGet("doctor/{email}")]
public async Task<ActionResult<List<AppointmentResponse>>> GetAppointmentsByDoctorEmail(string email)
{
    var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.Email == email);
    if (doctor == null)
        return NotFound($"Doctor with email {email} not found");

    var appointments = await _context.Appointments
        .Where(a => a.DoctorId == doctor.DoctorId && !a.IsDeleted)
        .Include(a => a.Patient)
        .Include(a => a.Doctor)
        .Select(a => new AppointmentResponse
        {
            AppointmentId = a.AppointmentId,
            PatientName = a.Patient.FirstName + " " + a.Patient.LastName,
            DoctorName = a.Doctor.FirstName + " " + a.Doctor.LastName,
            AppointmentDate = a.AppointmentDate,
            Reason = a.Reason,
            Status = a.Status
        })
        .ToListAsync();

    return Ok(appointments);
}
    
    [HttpPut("{id}")]
public async Task<IActionResult> UpdateAppointment(int id, UpdateAppointmentRequest request)
{
    var appointment = await _context.Appointments.FindAsync(id);
    if (appointment == null || appointment.IsDeleted)
        return NotFound();

    // Update fields
    appointment.PatientId = request.PatientId;
    appointment.DoctorId = request.DoctorId;
    appointment.AppointmentDate = request.AppointmentDate;
    appointment.Reason = request.Reason;
    appointment.Status = request.Status;

    await _context.SaveChangesAsync();
    return NoContent(); // 204 status on successful update
}

[HttpDelete("{id}")]
public async Task<IActionResult> DeleteAppointment(int id)
{
    var appointment = await _context.Appointments.FindAsync(id);
    if (appointment == null || appointment.IsDeleted)
        return NotFound();

    appointment.IsDeleted = true;  // Soft delete
    await _context.SaveChangesAsync();

    return NoContent();
}


}


}