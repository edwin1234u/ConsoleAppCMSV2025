using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCmsv2025.Model
{
    public class DoctorSpecialization
    {
        public int DoctorSpecializationId { get; set; }
        public int DoctorId { get; set; }
        public int SpecializationId { get; set; }
        public string Qualification { get; set; }
        public int? AwardedYear { get; set; }
        public bool IsActive { get; set; }

        public Doctor Doctor { get; set; }
        public DoctorSpecialization Specialization { get; set; }
    }
}
