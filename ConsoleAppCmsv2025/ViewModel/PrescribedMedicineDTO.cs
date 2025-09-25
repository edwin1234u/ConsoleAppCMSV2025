using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCmsv2025.ViewModel
{
    public class PrescribedMedicineDTO
    {
        public int PatientId { get; set; }
        public string PatientName { get; set; }
        public string MedicineName { get; set; }
        public string Dosage { get; set; }
        public int DoctorId { get; set; }
        public string Instructions { get; set; }
        public DateTime PrescribedOn { get; set; }
    }
}
