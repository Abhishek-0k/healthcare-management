using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealtcareApi.Data;
using HealtcareApi.Interfaces;
using HealtcareApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HealtcareApi.Repository
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly HealthCareContext _context;

        public DoctorRepository(HealthCareContext context)
        {
            _context = context;
        }
        public async Task<Doctor> CreateAsync(Doctor doctor)
        {
            await _context.Doctors.AddAsync(doctor);
            await _context.SaveChangesAsync();
            return doctor;
        }

        public async Task<Doctor> DeleteAsync(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null||doctor.IsDeleted)
                return null;
            doctor.IsDeleted = true;
            await _context.SaveChangesAsync();

            return doctor;
        }

        public async Task<List<Doctor>> GetAllAsync()
        {
            return await _context.Doctors
            .Where(d => !d.IsDeleted)
            .ToListAsync();
            
        }

        public async Task<Doctor?> GetByIdAsync(int id)
        {
            return await _context.Doctors.Where(d => d.DoctorId == id && !d.IsDeleted)  // Check not deleted
                                    .FirstOrDefaultAsync();
        }

        public async Task<Doctor> UpdateAsync(int id, Doctor updatedDoctor)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null)
                return null;
            doctor.FirstName = updatedDoctor.FirstName;
            doctor.LastName = updatedDoctor.LastName;
            doctor.Specialization = updatedDoctor.Specialization;
            doctor.PhoneNumber= updatedDoctor.PhoneNumber;
            doctor.Email= updatedDoctor.Email;

            await _context.SaveChangesAsync();
            return doctor;
        }
    }
}