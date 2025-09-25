using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCmsv2025.Model
{
    public class Doctor
    {
        public int DoctorId { get; set; }
        public decimal ConsultationFee { get; set; }
        public int SpecializationId { get; set; }
        public int UserId { get; set; }
        public bool IsActive { get; set; }

        public DoctorSpecialization Specialization { get; set; }
        public User User { get; set; }
        public ICollection<Appointment> Appointments { get; set; }
        public ICollection<DoctorSpecialization> DoctorSpecializations { get; set; }
    }
}
