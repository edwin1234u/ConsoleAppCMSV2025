using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCmsv2025.Model
{
    public class MedPrescription
    {
        public int MedicinePrescriptionId { get; set; }
        public int MedicineId { get; set; }
        public string Dosage { get; set; }
        public string Duration { get; set; }
        public int AppointmentId { get; set; }
        public bool IsActive { get; set; }

        public Medicine Medicine { get; set; }
        public Appointment Appointment { get; set; }
    }
}
