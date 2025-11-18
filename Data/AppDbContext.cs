using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PFIII_ApiRest.Models;


namespace PFIII_ApiRest.Data
{

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

        // // Doctor → Patients (1:N)
        // modelBuilder.Entity<Doctor>()
        //     .HasMany(d => d.Patients)
        //     .WithOne(p => p.Doctor)
        //     .HasForeignKey(p => p.DoctorId)
        //     .OnDelete(DeleteBehavior.SetNull); 

        // Doctor → Appointments (1:N)
        modelBuilder.Entity<Doctor>()
            .HasMany(d => d.Appointments)
            .WithOne(a => a.Doctor)
            .HasForeignKey(a => a.DoctorId)
            .OnDelete(DeleteBehavior.SetNull); 

        // Patient → Appointments (1:N)
        modelBuilder.Entity<Patient>()
            .HasMany(p => p.Appointments)
            .WithOne(a => a.Patient)
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.SetNull); 

        // User → CreatedAppointments (1:N)
        modelBuilder.Entity<User>()
            .HasMany(u => u.CreatedAppointments)
            .WithOne(a => a.CreatedByUser)
            .HasForeignKey(a => a.CreatedByUserId)
            .OnDelete(DeleteBehavior.SetNull); 

        }
    }

    
}