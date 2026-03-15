using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalSystem.Entities.PatientStatus
{
    public class ChronicCondition
    {
        public string DiseaseName { get; set; }  
        public DateTime DiagnosedDate { get; set; }  
        public string MedicationUsed { get; set; }  
    }
}
