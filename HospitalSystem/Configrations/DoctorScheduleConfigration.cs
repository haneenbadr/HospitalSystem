using HospitalSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalSystem.Configrations
{
    public class DoctorScheduleConfigration : IEntityTypeConfiguration<Entities.DoctorSchedule>
    {
        public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
        {
            builder.ToTable("DoctorSchedules", t =>
            {
                t.HasCheckConstraint("CK_Schedule_Times", "EndTime > StartTime");
            });

            builder.HasKey(s => s.Id);

            builder.Property(s => s.version).IsRowVersion();

            builder.HasIndex(s => new { s.DoctorId, s.IsBooked });
            builder.HasQueryFilter(s => !s.IsDeleted);

            builder.HasOne(s => s.Doctor)
           .WithMany(d => d.DoctorSchedules)
           .HasForeignKey(s => s.DoctorId)
           .OnDelete(DeleteBehavior.Cascade);

            builder.Property<DateTime>("CreatedAt").HasDefaultValueSql("GETDATE()");

        }
    }


}
