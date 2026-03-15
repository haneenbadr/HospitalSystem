using HospitalSystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalSystem.Entities
{
    public class Prescription : ISoftDelete
    {
        public int Id { get; set; }

        public int AppointmentId { get; set; }
        public Appointment Appointment { get; set; }

        public int MedicationId { get; set; }
        public Medication Medication { get; set; }

        public string Dosage { get; set; }    
        public string Frequency { get; set; }  

       
        public bool IsDeleted { get; set; }
        public DateTime LastModified { get; set; }
        public byte[] version { get; set; }
    }
}
