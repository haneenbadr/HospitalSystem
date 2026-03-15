using HospitalSystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalSystem.Entities
{
    public class Medication : ISoftDelete
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string GenericName { get; set; }  

       
        public bool IsDeleted { get; set; }
        public DateTime LastModified { get; set; }
        public byte[] version { get; set; }
 
        public ICollection<Prescription> Prescriptions { get; set; }
    }
}
