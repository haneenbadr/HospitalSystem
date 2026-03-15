using HospitalSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace HospitalSystem.Context
{
    public class HospitalDB : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Specialty> Specialties { get; set; }
        public DbSet<DoctorSchedule> DoctorSchedules { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Medication> Medications { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }




        protected override void OnConfiguring(DbContextOptionsBuilder builder)
            {
                builder
                    .UseSqlServer(@"Data Source=.;Initial Catalog=HospitalDB;Integrated Security=True;TrustServerCertificate=True; MultipleActiveResultSets=True");
                base.OnConfiguring(builder);
            }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                 modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        }
    }


