using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCmsv2025.ViewModel
{
    public class LabTestReportDTO
    {
        //public int ReportId { get; set; }
        public int LabTestReportId { get; set; }
        public int PatientId { get; set; }
        public string LabTestName { get; set; }
        public string Result { get; set; }
        public DateTime ReportDate { get; set; }  // Add this
    }
}
