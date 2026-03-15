using HospitalSystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalSystem.Entities
{
    public class Specialty :ISoftDelete
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string URLImage { get; set; }

        public ICollection<Doctor> Doctors { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime LastModified { get; set; }
        public byte[] version { get; set; }

    }
}
