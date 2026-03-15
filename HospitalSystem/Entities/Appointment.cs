using HospitalSystem.Enums;
using HospitalSystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalSystem.Entities
{
    public class Appointment : ISoftDelete
    {
        public int ID { get; set; }
        public int PatientID { get; set; }
        public Patient Patient { get; set; }
        public int scheduleID { get; set; }
        public DoctorSchedule schedule { get; set; }
        public AppointmentStatus status { get; set; }
        public string canselReason { get; set; }

        public ICollection<Prescription> Prescriptions { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime LastModified { get; set; }
        public byte[] version { get; set; }
    }
}
