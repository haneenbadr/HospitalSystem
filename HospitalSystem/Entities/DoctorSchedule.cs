using HospitalSystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalSystem.Entities
{
    public class DoctorSchedule : ISoftDelete
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsBooked { get; set; }

   
        public byte[] version { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime LastModified { get; set; }
      
    }
}
