using HospitalSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalSystem.Configrations
{
    public class MedicationConfigration : IEntityTypeConfiguration<Entities.Medication>
    {
        public void Configure(EntityTypeBuilder<Medication> builder)
        {
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Name).IsRequired().HasMaxLength(100);
            builder.Property(m => m.version).IsRowVersion();
            builder.HasQueryFilter(m => !m.IsDeleted);
            builder.Property<DateTime>("CreatedAt").HasDefaultValueSql("GETDATE()");

        }
    }
}
