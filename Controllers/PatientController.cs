using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealtcareApi.Data;
using HealtcareApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HealtcareApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        private readonly HealthCareContext _context;

        public PatientController(HealthCareContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Patient>>> GetAllPatients()
        {
            try
            {
                var patients = await _context.Patients
                .Where(p => !p.IsDeleted)
                .ToListAsync();
                return Ok(patients);
            }
            catch
            {
                return StatusCode(500, "Error retrieving data from the database.");
            }
        }

        [HttpGet("{patientId}")]
        public async Task<ActionResult<Patient>> GetPatientById(int patientId)
        {
            try
            {
                var patient = await _context.Patients
                .Where(p => p.PatientId == patientId && !p.IsDeleted)
                .FirstOrDefaultAsync();
                if (patient == null)
                    return NotFound("Patient not found.");

                return Ok(patient);
            }
            catch
            {
                return StatusCode(500, "Error retrieving data from the database.");
            }
        }

        [HttpPost]
        public async Task<ActionResult<Patient>> AddPatient(Patient newPatient)
        {
            if (newPatient == null)
                return BadRequest("Patient data is required.");

            try
            {
                _context.Patients.Add(newPatient);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetPatientById), new { patientId = newPatient.PatientId }, newPatient);
            }
            catch
            {
                return StatusCode(500, "Error saving patient to the database.");
            }
        }

        [HttpPut("{patientId}")]
        public async Task<IActionResult> UpdatePatient(int patientId, Patient updatedPatient)
        {
            if (updatedPatient == null || patientId != updatedPatient.PatientId)
                return BadRequest("Invalid patient data.");

            try
            {
                var patient = await _context.Patients.FindAsync(patientId);
                if (patient == null)
                    return NotFound("Patient not found.");

                patient.FirstName = updatedPatient.FirstName;
                patient.LastName = updatedPatient.LastName;
                patient.DateOfBirth = updatedPatient.DateOfBirth;
                patient.Gender = updatedPatient.Gender;
                patient.PhoneNumber = updatedPatient.PhoneNumber;
                patient.Address = updatedPatient.Address;
                patient.Email = updatedPatient.Email;

                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch
            {
                return StatusCode(500, "Error updating the patient in the database.");
            }
        }

        [HttpDelete("{patientId}")]
        public async Task<IActionResult> DeletePatient(int patientId)
        {
            try
            {
                var patient = await _context.Patients.FindAsync(patientId);
                if (patient == null || patient.IsDeleted)
                    return NotFound("Patient not found.");

                patient.IsDeleted = true;
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch
            {
                return StatusCode(500, "Error deleting the patient from the database.");
            }
        }
    }
}