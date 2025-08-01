using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealtcareApi.Models;

namespace HealtcareApi.Interfaces
{
    public interface IDoctorRepository
    {
        Task<List<Doctor>> GetAllAsync();
        Task<Doctor?> GetByIdAsync(int id);
        Task<Doctor> CreateAsync(Doctor doctor);
        Task<Doctor> UpdateAsync(int id, Doctor updatedDoctor);
        Task<Doctor> DeleteAsync(int id);

    }
}