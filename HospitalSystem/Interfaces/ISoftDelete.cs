using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalSystem.Interfaces
{
    public interface ISoftDelete
    {
        public bool IsDeleted { get; set; }
    }
}
