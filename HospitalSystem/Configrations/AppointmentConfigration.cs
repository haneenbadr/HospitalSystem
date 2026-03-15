using HospitalSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalSystem.Configrations
{
    public class AppointmentConfigration : IEntityTypeConfiguration<Entities.Appointment>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Entities.Appointment> builder)
        {
            builder.HasKey(a => a.ID);

            
            builder.HasOne(a => a.schedule)
                   .WithOne()  
                   .HasForeignKey<Appointment>(a => a.scheduleID)
                   .OnDelete(DeleteBehavior.Restrict);
             builder.HasIndex(a => a.scheduleID).IsUnique();

              
            builder.HasOne(a => a.Patient)
                   .WithMany(p => p.Appointments)  
                   .HasForeignKey(a => a.PatientID)
                   .OnDelete(DeleteBehavior.Cascade);
 
            builder.Property(a => a.version).IsRowVersion();
            builder.HasQueryFilter(a => !a.IsDeleted);
            builder.Property<DateTime>("CreatedAt").HasDefaultValueSql("GETDATE()");
        }
    }
}
