using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCmsv2025.ViewModel
{
    public class AppointmentDTO
    {
        public int AppointmentId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public int TokenNumber { get; set; }
        public string ConsultationStatus { get; set; }

        // Related data
        public string PatientName { get; set; }
        public string DoctorName { get; set; }
        public string Specialization { get; set; }
        public int DoctorId { get; set; } // Add this

        public int PatientId { get; set; }

        public bool IsActive { get; set; }
        public DateTime AppointmentDateTime { get; set; }



    }
}
