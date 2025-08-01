using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealtcareApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HealtcareApi.Data
{
    public class HealthCareContext : DbContext
    {
        public HealthCareContext(DbContextOptions<HealthCareContext> options) : base(options)
        {

        }
        public required DbSet<User> Users { get; set; }
        public required DbSet<Patient> Patients { get; set; }

        public required DbSet<Doctor> Doctors { get; set; }

        public required DbSet<Appointment> Appointments { get; set; }


    }
}