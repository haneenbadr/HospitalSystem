using HospitalSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalSystem.Configrations
{
    public class PrescriptionConfigration : IEntityTypeConfiguration<Entities.Prescription>
    {
        public void Configure(EntityTypeBuilder<Prescription> builder)
        {
            builder.HasKey(p => p.Id);

            
            builder.HasOne(p => p.Appointment)
                   .WithMany(a => a.Prescriptions)  
                   .HasForeignKey(p => p.AppointmentId);

          
            builder.HasOne(p => p.Medication)
                   .WithMany(m => m.Prescriptions)
                   .HasForeignKey(p => p.MedicationId);

            builder.Property(p => p.Dosage).IsRequired().HasMaxLength(100);
            builder.Property(p => p.version).IsRowVersion();
            builder.HasQueryFilter(p => !p.IsDeleted);
            builder.Property<DateTime>("CreatedAt").HasDefaultValueSql("GETDATE()");
        }
    }
}
