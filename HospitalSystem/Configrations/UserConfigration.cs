using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalSystem.Configrations
{
    public class UserConfigration : IEntityTypeConfiguration<Entities.User>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Entities.User> builder)
        {
            builder.HasKey(u => u.ID);
            builder.Property(u => u.FullName).IsRequired().HasMaxLength(100);

            builder.Property(u => u.NationalId).IsRequired().HasMaxLength(20);
            builder.HasIndex(u => u.NationalId).IsUnique();


            builder.Property(u => u.DateOfBirth).IsRequired();
            builder.HasCheckConstraint("CK_DateOfBirth", "DateOfBirth < GETDATE()");


            builder.Property(g => g.gender).IsRequired();
            builder.Property(u => u.version).IsRowVersion();

            builder.HasQueryFilter(u => !u.IsDeleted);


            builder.Property<DateTime>("CreatedAt")
           .HasDefaultValueSql("GETDATE()");

            builder.Property(u => u.LastModified)
           .HasDefaultValueSql("GETDATE()");


            builder.UseTptMappingStrategy();



        }
    }
}
