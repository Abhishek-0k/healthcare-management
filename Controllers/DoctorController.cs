using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealtcareApi.Data;
using HealtcareApi.Interfaces;
using HealtcareApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HealtcareApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorController : ControllerBase
    {
        private readonly HealthCareContext _context;
        private readonly IDoctorRepository _doctorRepo;

        public DoctorController(HealthCareContext context,IDoctorRepository doctorRepo)
        {
            _doctorRepo= doctorRepo;
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<List<Doctor>>> GetDoctors()
        {
            var doctor=await _doctorRepo.GetAllAsync();
            return Ok(doctor);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Doctor>> GetDoctorById(int id)
        {
            var doctor = await _doctorRepo.GetByIdAsync(id);
            if (doctor == null)
                return NotFound();
            return Ok(doctor);
        }
        [HttpPost]
        public async Task<ActionResult<Doctor>> AddDoctor(Doctor doctor)
        {
            await _doctorRepo.CreateAsync(doctor);
            return CreatedAtAction(nameof(GetDoctorById), new { id = doctor.DoctorId }, doctor);
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateDoctor(int id, Doctor updatedDoctor)
        {
            var doctor = await _doctorRepo.UpdateAsync(id,updatedDoctor);
            if (doctor == null)
                return NotFound();
            return Ok(doctor);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDoctor(int id)
        {
            var doctor = await _doctorRepo.DeleteAsync(id);

            if (doctor == null)
                return NotFound();

            return NoContent();
        }
    }
}