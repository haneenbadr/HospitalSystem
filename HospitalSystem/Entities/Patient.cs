using HospitalSystem.Entities.PatientStatus;
using HospitalSystem.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalSystem.Entities
{
    public class Patient : User
    {
        public BloodType bloodType { get; set; }
        public Allergy allergy { get; set; }
        public ChronicCondition ChronicCondition { get; set; }

        public ICollection<Appointment> Appointments { get; set; }
    }
}