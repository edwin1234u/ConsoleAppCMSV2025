using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCmsv2025.ViewModel
{
    public class PrescribedLabTestDTO
    {
        public int PatientId { get; set; }
        public string PatientName { get; set; }
        public int DoctorId { get; set; }
        public string LabTestName { get; set; }
        public string Instructions { get; set; }
        public DateTime PrescribedOn { get; set; }
    }
}
