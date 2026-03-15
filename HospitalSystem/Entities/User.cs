using HospitalSystem.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using static System.Net.Mime.MediaTypeNames;
using HospitalSystem.Interfaces;

namespace HospitalSystem.Entities
{
    public abstract class User : ISoftDelete
    {
        public int ID { get; set; }
        public string FullName { get; set; }
        public string NationalId { get; set; }
        public DateTime DateOfBirth { get; set; }
        public Gender gender { get; set; }

        public byte[] version { get; set; }
        public string ImageUrl { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime LastModified { get; set; }
    }
}
