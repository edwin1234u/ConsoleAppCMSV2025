using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCmsv2025.Model
{
    public class Appointment
    {
        public int AppointmentId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public int TokenNumber { get; set; }
        public string ConsultationStatus { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public int UserId { get; set; }
        public bool IsActive { get; set; }

        public Patient Patient { get; set; }
        public Doctor Doctor { get; set; }
        public User User { get; set; }
        public ICollection<Consultation> Consultations { get; set; }
        public ICollection<MedPrescription> MedPrescriptions { get; set; }
        public ICollection<LabPrescription> LabPrescriptions { get; set; }
    }
}
