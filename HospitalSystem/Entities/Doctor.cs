using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalSystem.Entities
{
    public class Doctor :User
    {
        public string LicenseNumber { get; set; }
        public DateTime HireDate { get; set; }
        public decimal HourRate { get; set; }

        public int SpecialtyID { get; set; }
        public ICollection<DoctorSchedule> DoctorSchedules { get; set; }
        public Specialty Specialty { get; set; }
    }
}
