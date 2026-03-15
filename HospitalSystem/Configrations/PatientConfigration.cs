using HospitalSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalSystem.Configrations
{
    public class PatientConfigration : IEntityTypeConfiguration<Entities.Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.ToTable("Patients");

            builder.Property(p => p.bloodType)
                .IsRequired();

            builder.OwnsOne(p => p.allergy, a =>
            {
                a.Property(al => al.Name).HasMaxLength(100);
                a.Property(al => al.Reaction).HasMaxLength(200);
                a.Property(al => al.Severity).HasMaxLength(50);
            });
            builder.OwnsOne(p => p.ChronicCondition, c =>
            {
                c.Property(cc => cc.DiseaseName).HasMaxLength(100);
                c.Property(cc => cc.DiagnosedDate).IsRequired();
                c.Property(cc => cc.MedicationUsed).HasMaxLength(200);
            });


            
        }
    }
}
