using HospitalSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalSystem.Configrations
{
    public class SpecialtyConfigration : IEntityTypeConfiguration<Entities.Specialty>
    {
        public void Configure(EntityTypeBuilder<Specialty> builder)
        {
            builder.HasKey(s => s.ID);

            
            builder.Property(s => s.Name)
                   .IsRequired()
                   .HasMaxLength(100);
            builder.HasIndex(n => n.Name);

            builder.Property(s => s.Description)
                   .HasMaxLength(500);

             
            builder.Property(s => s.version).IsRowVersion();
            builder.HasQueryFilter(s => !s.IsDeleted);

            builder.Property<DateTime>("CreatedAt")
                   .HasDefaultValueSql("GETDATE()");

           
        }
    }
}
