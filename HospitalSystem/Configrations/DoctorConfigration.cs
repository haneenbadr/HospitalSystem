using HospitalSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalSystem.Configrations
{
    public class DoctorConfigration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)

        {

            builder.ToTable("Doctors", t =>
            {
                t.HasCheckConstraint("CK_Doctor_HourRate", "HourRate > 0");
                t.HasCheckConstraint("CK_Doctor_HireDate", "HireDate <= GETDATE()");
            });


            builder.Property(d => d.HourRate).HasColumnType("decimal(18,2)").IsRequired();

            builder.Property(d => d.LicenseNumber).IsRequired().HasMaxLength(50);
            builder.HasIndex(l => l.LicenseNumber).IsUnique();


            builder.Property(d => d.HireDate).IsRequired();
            

            builder.HasOne(s => s.Specialty)
                .WithMany(d => d.Doctors)
                .HasForeignKey(d => d.SpecialtyID)
                .OnDelete(DeleteBehavior.Restrict);

             
        }
    }
}
